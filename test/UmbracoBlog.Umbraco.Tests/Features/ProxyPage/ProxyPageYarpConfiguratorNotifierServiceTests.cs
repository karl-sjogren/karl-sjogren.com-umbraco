using UmbracoBlog.Umbraco.Features.ProxyPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ProxyPage;

public class ProxyPageYarpConfiguratorNotifierServiceTests {
    [Fact]
    public void NotifyUpdate_SignalsWaitingHandle() {
        // Arrange
        var service = new ProxyPageYarpConfiguratorNotifierService();

        // Act
        service.NotifyUpdate();

        // Assert
        service.WorkAvailable.WaitOne(TimeSpan.FromSeconds(1)).ShouldBeTrue();
    }
}
