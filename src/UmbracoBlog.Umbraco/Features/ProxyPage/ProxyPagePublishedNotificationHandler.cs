using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public class ProxyPagePublishedNotificationHandler : INotificationAsyncHandler<ContentPublishedNotification> {
    private readonly IProxyPageYarpConfiguratorNotifierService _proxyPageYarpConfiguratorNotifierService;

    public ProxyPagePublishedNotificationHandler(IProxyPageYarpConfiguratorNotifierService proxyPageYarpConfiguratorNotifierService) {
        _proxyPageYarpConfiguratorNotifierService = proxyPageYarpConfiguratorNotifierService;
    }

    public Task HandleAsync(ContentPublishedNotification notification, CancellationToken cancellationToken) {
        var proxyPageNotifications = notification
            .PublishedEntities
            .Where(x => x.ContentType.Alias == Core.Documents.ProxyPage.ModelTypeAlias)
            .ToArray();

        if(proxyPageNotifications.Length == 0) {
            return Task.CompletedTask;
        }

        _proxyPageYarpConfiguratorNotifierService.NotifyUpdate();
        return Task.CompletedTask;
    }
}
