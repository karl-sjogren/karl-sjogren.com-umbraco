using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Web;
using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;

namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public class ProxyPageYarpConfiguratorService : BackgroundService {
    private readonly InMemoryConfigProvider _inMemoryConfigProvider;
    private readonly IProxyPageYarpConfiguratorNotifierService _proxyPageYarpConfiguratorNotifierService;
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<ProxyPageYarpConfiguratorService> _logger;

    public ProxyPageYarpConfiguratorService(
            InMemoryConfigProvider inMemoryConfigProvider,
            IProxyPageYarpConfiguratorNotifierService proxyPageYarpConfiguratorNotifierService,
            IServiceScopeFactory serviceScopeFactory,
            ILogger<ProxyPageYarpConfiguratorService> logger) {
        _inMemoryConfigProvider = inMemoryConfigProvider;
        _proxyPageYarpConfiguratorNotifierService = proxyPageYarpConfiguratorNotifierService;
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    private async Task UpdateConfigurationAsync() {
        using var scope = _serviceScopeFactory.CreateScope();
        var umbracoContextFactory = scope.ServiceProvider.GetRequiredService<IUmbracoContextFactory>();
        using var umbracoContext = umbracoContextFactory.EnsureUmbracoContext();

        var publishedContentQuery = scope.ServiceProvider.GetRequiredService<IPublishedContentQuery>();
        var friendlyPublishedContentHelper = scope.ServiceProvider.GetRequiredService<IFriendlyPublishedContentHelper>();

        UpdateConfiguration(publishedContentQuery, friendlyPublishedContentHelper);
    }

    internal void UpdateConfiguration(
        IPublishedContentQuery publishedContentQuery,
        IFriendlyPublishedContentHelper friendlyPublishedContentHelper) {
        var startPage = publishedContentQuery.ContentAtRoot().FirstOrDefault();
        if(startPage == null) {
            _logger.LogWarning("Start page not found. Clearing YARP configuration.");
            _inMemoryConfigProvider.Update([], []);
            return;
        }

        var proxyPages = friendlyPublishedContentHelper
            .DescendantsOfType(startPage, Core.Documents.ProxyPage.ModelTypeAlias)
            .OfType<Core.Documents.ProxyPage>()
            .ToArray();

        if(proxyPages.Length == 0) {
            _logger.LogInformation("No proxy pages found. Clearing YARP configuration.");
            _inMemoryConfigProvider.Update([], []);
            return;
        }

        _logger.LogInformation("Updating YARP configuration with {ProxyPageCount} proxy pages.", proxyPages.Length);

        var routes = new List<RouteConfig>();
        var clusters = new List<ClusterConfig>();

        foreach(var proxyPage in proxyPages) {
            var path = friendlyPublishedContentHelper.Url(proxyPage);
            var proxyTo = proxyPage.ProxyTo;

            if(string.IsNullOrWhiteSpace(proxyTo)) {
                _logger.LogWarning("Proxy page {ProxyPageId} has no ProxyTo value. Skipping.", proxyPage.Id);
                continue;
            }

            var routeConfig = new RouteConfig {
                RouteId = proxyPage.Id.ToString() + "-route",
                ClusterId = proxyPage.Id.ToString() + "-cluster",
                Match = new RouteMatch {
                    Path = path + "{**catch-all}"
                }
            }
                .WithTransformPathRemovePrefix(path.TrimEnd('/'));

            routes.Add(routeConfig);

            clusters.Add(new ClusterConfig {
                ClusterId = proxyPage.Id.ToString() + "-cluster",
                Destinations = new Dictionary<string, DestinationConfig> {
                    { "default", new DestinationConfig { Address = proxyTo } }
                }
            });
        }

        _inMemoryConfigProvider.Update(routes, clusters);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken) {
        // Initial update of the YARP configuration.
        await UpdateConfigurationAsync();

        while(!stoppingToken.IsCancellationRequested) {
            _logger.LogInformation("Waiting for proxy page updates or stopping token.");
            var signaled = WaitHandle.WaitAny([_proxyPageYarpConfiguratorNotifierService.WorkAvailable, stoppingToken.WaitHandle]);
            if(signaled == 1) {
                _logger.LogInformation("Stopping token was signaled. Exiting the loop.");
                break;
            }

            try {
                await UpdateConfigurationAsync();
            } catch(Exception ex) {
                _logger.LogError(ex, "Error occurred updating YARP configuration.");
            }
        }
    }
}
