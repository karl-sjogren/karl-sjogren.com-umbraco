using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Notifications;
using Umbraco.Cms.Web.Common.ApplicationBuilder;
using Yarp.ReverseProxy.Configuration;

namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public class ProxyPageComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        var emptyRouteConfig = Array.Empty<RouteConfig>();
        var emptyClusterConfig = Array.Empty<ClusterConfig>();

        builder.Services.AddReverseProxy().LoadFromMemory(emptyRouteConfig, emptyClusterConfig);
        builder.Services.AddSingleton<IProxyPageYarpConfiguratorNotifierService, ProxyPageYarpConfiguratorNotifierService>();
        builder.Services.AddHostedService<ProxyPageYarpConfiguratorService>();

        builder.AddNotificationAsyncHandler<ContentPublishedNotification, ProxyPagePublishedNotificationHandler>();

        builder.Services.Configure<UmbracoPipelineOptions>(options => {
            options.AddFilter(new UmbracoPipelineFilter(
                "YARP",
                preMapEndpoints: app => app.MapReverseProxy()
            ));
        });
    }
}
