namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public class ProxyPageYarpConfiguratorNotifierService : IDisposable, IProxyPageYarpConfiguratorNotifierService {
    private static AutoResetEvent _workAvailable { get; } = new(false);

    public WaitHandle WorkAvailable => _workAvailable;

    public void NotifyUpdate() {
        _workAvailable.Set();
    }

    public void Dispose() {
        _workAvailable.Dispose();
    }
}
