using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using UmbracoBlog.Umbraco.Features.ProxyPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ProxyPage;

public class ProxyPagePublishedNotificationHandlerTests {
    [Fact]
    public async Task HandleAsync_ProxyPagePublished_NotifiesConfigurationUpdateAsync() {
        var notifier = A.Fake<IProxyPageYarpConfiguratorNotifierService>();
        var content = A.Fake<IContent>();
        var contentType = A.Fake<ISimpleContentType>();
        A.CallTo(() => content.ContentType).Returns(contentType);
        A.CallTo(() => contentType.Alias).Returns(Core.Documents.ProxyPage.ModelTypeAlias);
        var handler = new ProxyPagePublishedNotificationHandler(notifier);

        await handler.HandleAsync(
            new ContentPublishedNotification([content], new EventMessages()),
            TestCancellationToken);

        A.CallTo(() => notifier.NotifyUpdate()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task HandleAsync_NoProxyPages_DoesNotNotifyAsync() {
        var notifier = A.Fake<IProxyPageYarpConfiguratorNotifierService>();
        var content = A.Fake<IContent>();
        var contentType = A.Fake<ISimpleContentType>();
        A.CallTo(() => content.ContentType).Returns(contentType);
        A.CallTo(() => contentType.Alias).Returns(Core.Documents.ContentPage.ModelTypeAlias);
        var handler = new ProxyPagePublishedNotificationHandler(notifier);

        await handler.HandleAsync(
            new ContentPublishedNotification([content], new EventMessages()),
            TestCancellationToken);

        A.CallTo(() => notifier.NotifyUpdate()).MustNotHaveHappened();
    }
}
