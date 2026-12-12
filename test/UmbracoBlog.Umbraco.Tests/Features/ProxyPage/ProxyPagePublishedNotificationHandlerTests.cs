using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Notifications;
using UmbracoBlog.Umbraco.Features.ProxyPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ProxyPage;

public class ProxyPagePublishedNotificationHandlerTests {
    [Fact]
    public async Task HandleAsync_ProxyPagePublished_NotifiesConfigurationUpdateAsync() {
        // Arrange
        var content = A.Fake<IContent>();
        var contentType = A.Fake<ISimpleContentType>();
        A.CallTo(() => content.ContentType).Returns(contentType);
        A.CallTo(() => contentType.Alias).Returns(Core.Documents.ProxyPage.ModelTypeAlias);

        var notification = new ContentPublishedNotification([content], new EventMessages());

        var notifier = A.Fake<IProxyPageYarpConfiguratorNotifierService>();
        var handler = new ProxyPagePublishedNotificationHandler(notifier);

        // Act
        await handler.HandleAsync(notification, TestCancellationToken);

        // Assert
        A.CallTo(() => notifier.NotifyUpdate()).MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task HandleAsync_NoProxyPages_DoesNotNotifyAsync() {
        // Arrange
        var content = A.Fake<IContent>();
        var contentType = A.Fake<ISimpleContentType>();
        A.CallTo(() => content.ContentType).Returns(contentType);
        A.CallTo(() => contentType.Alias).Returns(Core.Documents.ContentPage.ModelTypeAlias);

        var notification = new ContentPublishedNotification([content], new EventMessages());

        var notifier = A.Fake<IProxyPageYarpConfiguratorNotifierService>();
        var handler = new ProxyPagePublishedNotificationHandler(notifier);

        // Act
        await handler.HandleAsync(notification, TestCancellationToken);

        // Assert
        A.CallTo(() => notifier.NotifyUpdate()).MustNotHaveHappened();
    }
}
