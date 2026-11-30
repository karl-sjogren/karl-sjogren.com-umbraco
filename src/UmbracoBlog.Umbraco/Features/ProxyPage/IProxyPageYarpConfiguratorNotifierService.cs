namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public interface IProxyPageYarpConfiguratorNotifierService {
    WaitHandle WorkAvailable { get; }
    void NotifyUpdate();
}
