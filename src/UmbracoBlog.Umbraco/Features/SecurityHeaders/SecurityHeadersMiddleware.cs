namespace UmbracoBlog.Umbraco.Features.SecurityHeaders;

public class SecurityHeadersMiddleware {
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context) {
        // Can't apply CSP to Umbraco backend, so lets just skip it all
        if(context.Request.Path.StartsWithSegments("/umbraco", StringComparison.OrdinalIgnoreCase)) {
            await _next(context);
            return;
        }

        context.Response.Headers.TryAdd("X-Frame-Options", "SAMEORIGIN");
        context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
        context.Response.Headers.TryAdd("Referrer-Policy", "no-referrer-when-downgrade");

        var nonce = GetCspNonce();
        context.SetCspNonce(nonce);

        string[] cspDirectives = [
            "default-src 'self'",
            $"script-src 'report-sample' 'self' 'nonce-{nonce}' https://static.cloudflareinsights.com",
            "style-src 'report-sample' 'self' 'unsafe-inline'",
            "object-src 'none'",
            "base-uri 'self'",
            "connect-src 'self' https://cloudflareinsights.com",
            "font-src 'self'",
            "frame-src 'self'",
            "img-src 'self'",
            "manifest-src 'self'",
            "media-src 'self'",
            //"report-uri /csp-report",
            "worker-src 'none'"
        ];

        var hostingEnvironment = context.RequestServices.GetRequiredService<IWebHostEnvironment>();
        if(hostingEnvironment.IsDevelopment()) {
            context.Response.Headers.TryAdd("Content-Security-Policy-Report-Only", string.Join("; ", cspDirectives));
        } else {
            context.Response.Headers.TryAdd("Content-Security-Policy", string.Join("; ", cspDirectives));
        }

        await _next(context);
    }

    private string GetCspNonce() {
        Span<byte> nonceBytes = stackalloc byte[16];
        Random.Shared.NextBytes(nonceBytes);
        return Convert.ToBase64String(nonceBytes);
    }
}
