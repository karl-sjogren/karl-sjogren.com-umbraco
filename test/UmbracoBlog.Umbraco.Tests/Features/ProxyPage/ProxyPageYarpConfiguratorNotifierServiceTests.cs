using UmbracoBlog.Umbraco.Features.ProxyPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ProxyPage;

public class ProxyPageYarpConfiguratorNotifierServiceTests {
    [Fact]
    public void NotifyUpdate_SignalsWaitingHandle() {
        var service = new ProxyPageYarpConfiguratorNotifierService();

        service.NotifyUpdate();

        service.WorkAvailable.WaitOne(TimeSpan.FromSeconds(1)).ShouldBeTrue();
    }
}
