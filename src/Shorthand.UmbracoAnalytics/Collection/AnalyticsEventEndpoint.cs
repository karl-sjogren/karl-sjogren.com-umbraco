using System.Text.Json;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Shorthand.UmbracoAnalytics.Collection;

internal sealed class AnalyticsEventEndpoint : IDisposable {
    internal const int MaxBodyLength = 2048;
    internal const int MaxPathLength = 512;
    internal const int MaxEventsPerMinute = 60;

    private static readonly JsonSerializerOptions _serializerOptions = new(JsonSerializerDefaults.Web);

    private readonly IAnalyticsEventQueue _queue;
    private readonly IClientIpResolver _clientIpResolver;
    private readonly IDailySaltProvider _saltProvider;
    private readonly IOptions<UmbracoAnalyticsOptions> _options;
    private readonly TimeProvider _timeProvider;
    private readonly PartitionedRateLimiter<long> _rateLimiter;

    public AnalyticsEventEndpoint(
            IAnalyticsEventQueue queue,
            IClientIpResolver clientIpResolver,
            IDailySaltProvider saltProvider,
            IOptions<UmbracoAnalyticsOptions> options,
            TimeProvider timeProvider) {
        _queue = queue;
        _clientIpResolver = clientIpResolver;
        _saltProvider = saltProvider;
        _options = options;
        _timeProvider = timeProvider;
        _rateLimiter = PartitionedRateLimiter.Create<long, long>(visitorHash => RateLimitPartition.GetFixedWindowLimiter(
            visitorHash,
            _ => new FixedWindowRateLimiterOptions { PermitLimit = MaxEventsPerMinute, Window = TimeSpan.FromMinutes(1), QueueLimit = 0 }));
    }

    public async Task<IResult> HandleAsync(HttpContext httpContext, CancellationToken cancellationToken) {
        var options = _options.Value;
        if(!options.Enabled) {
            return Results.NotFound();
        }

        var request = httpContext.Request;
        if(!IsSameOrigin(request)) {
            return Results.StatusCode(StatusCodes.Status403Forbidden);
        }

        var userAgent = request.Headers.UserAgent.ToString();
        if(BotDetector.IsBot(userAgent)) {
            return Results.NoContent();
        }

        var body = await ReadBodyAsync(request, cancellationToken);
        if(body is null) {
            return Results.StatusCode(StatusCodes.Status413PayloadTooLarge);
        }

        var eventRequest = Deserialize(body);
        if(eventRequest is null || !TryGetEventType(eventRequest, out var eventType) || !IsValidPath(eventRequest.Path)) {
            return Results.BadRequest();
        }

        if(eventType == AnalyticsEventType.Engagement && eventRequest.EngagedMs is not > 0) {
            return Results.BadRequest();
        }

        var host = request.Host.Host;
        var clientIp = _clientIpResolver.GetClientIp(httpContext) ?? string.Empty;
        var salts = await _saltProvider.GetSaltsAsync(cancellationToken);
        var visitorHash = VisitorHasher.ComputeHash(salts.Current, host, clientIp, userAgent);

        using var lease = _rateLimiter.AttemptAcquire(visitorHash);
        if(!lease.IsAcquired) {
            return Results.StatusCode(StatusCodes.Status429TooManyRequests);
        }

        var classification = UserAgentClassifier.Classify(userAgent);

        _queue.TryEnqueue(new AnalyticsEvent {
            Type = eventType,
            Timestamp = _timeProvider.GetUtcNow(),
            Day = salts.Day,
            VisitorHash = visitorHash,
            PreviousDayVisitorHash = salts.Previous is null ? null : VisitorHasher.ComputeHash(salts.Previous, host, clientIp, userAgent),
            Path = eventRequest.Path!,
            ContentKey = Guid.TryParse(eventRequest.ContentKey, out var contentKey) ? contentKey : null,
            ReferrerSource = ReferrerNormalizer.GetSource(eventRequest.Referrer, eventRequest.UtmSource, host),
            Country = GetCountry(request, options.CountryHeader),
            Device = classification.Device,
            Browser = classification.Browser,
            OperatingSystem = classification.OperatingSystem,
            EngagedMilliseconds = eventRequest.EngagedMs ?? 0
        });

        return Results.Accepted();
    }

    public void Dispose() =>
        _rateLimiter.Dispose();

    // Browsers send Origin with POST requests, Referer is checked when a privacy setting strips it
    internal static bool IsSameOrigin(HttpRequest request) {
        var origin = request.Headers.Origin.ToString();
        if(string.IsNullOrEmpty(origin)) {
            origin = request.Headers.Referer.ToString();
        }

        if(string.IsNullOrEmpty(origin)) {
            return true;
        }

        return Uri.TryCreate(origin, UriKind.Absolute, out var originUri)
            && string.Equals(originUri.Authority, request.Host.Value, StringComparison.OrdinalIgnoreCase);
    }

    internal static string? GetCountry(HttpRequest request, string? countryHeader) {
        if(string.IsNullOrWhiteSpace(countryHeader)) {
            return null;
        }

        var country = request.Headers[countryHeader].ToString().Trim().ToUpperInvariant();

        // Cloudflare uses XX for unknown and T1 for Tor
        if(country.Length != 2 || country is "XX" or "T1" || !country.All(char.IsAsciiLetter)) {
            return null;
        }

        return country;
    }

    internal static bool IsValidPath([NotNullWhen(true)] string? path) =>
        !string.IsNullOrWhiteSpace(path)
        && path.Length <= MaxPathLength
        && path.StartsWith('/', StringComparison.Ordinal)
        && !path.Contains('?', StringComparison.Ordinal)
        && !path.Contains('#', StringComparison.Ordinal);

    private static async Task<string?> ReadBodyAsync(HttpRequest request, CancellationToken cancellationToken) {
        if(request.ContentLength > MaxBodyLength) {
            return null;
        }

        var buffer = new char[MaxBodyLength + 1];
        using var reader = new StreamReader(request.Body);
        var length = await reader.ReadBlockAsync(buffer.AsMemory(), cancellationToken);

        return length > MaxBodyLength ? null : new string(buffer, 0, length);
    }

    private static AnalyticsEventRequest? Deserialize(string body) {
        try {
            return JsonSerializer.Deserialize<AnalyticsEventRequest>(body, _serializerOptions);
        } catch(JsonException) {
            return null;
        }
    }

    private static bool TryGetEventType(AnalyticsEventRequest request, out AnalyticsEventType eventType) {
        eventType = request.Type switch {
            "pageview" => AnalyticsEventType.Pageview,
            "engagement" => AnalyticsEventType.Engagement,
            _ => (AnalyticsEventType)(-1)
        };

        return Enum.IsDefined(eventType);
    }
}
