using Microsoft.Extensions.DependencyInjection;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Yarp.ReverseProxy.Configuration;
using UmbracoBlog.Umbraco.Features.ProxyPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ProxyPage;

public class ProxyPageYarpConfiguratorServiceTests {
    private readonly IPublishedContentQuery _publishedContentQuery = A.Fake<IPublishedContentQuery>();
    private readonly IFriendlyPublishedContentHelper _friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();

    [Fact]
    public void UpdateConfiguration_NoStartPage_ClearsRoutesAndClusters() {
        // Arrange
        var provider = new InMemoryConfigProvider(
            [new RouteConfig { RouteId = "old", ClusterId = "old", Match = new RouteMatch { Path = "/old" } }],
            [new ClusterConfig { ClusterId = "old" }]);

        var service = CreateService(provider);

        // Act
        service.UpdateConfiguration(_publishedContentQuery, _friendlyHelper);

        // Assert
        provider.GetConfig().Routes.ShouldBeEmpty();
        provider.GetConfig().Clusters.ShouldBeEmpty();
    }

    [Fact]
    public void UpdateConfiguration_ProxyPages_CreatesRoutesAndClustersAndSkipsMissingDestination() {
        // Arrange
        var startPage = A.Fake<IPublishedContent>();
        var validPage = CreateProxyPage(1, "https://example.com/api");
        var invalidPage = CreateProxyPage(2, null);

        A.CallTo(() => _publishedContentQuery.ContentAtRoot()).Returns([startPage]);
        A.CallTo(_friendlyHelper)
            .WithReturnType<IEnumerable<IPublishedContent>>()
            .Returns([validPage, invalidPage]);
        A.CallTo(() => _friendlyHelper.Url(validPage, A<string?>._, A<UrlMode>._))
            .Returns("/proxy/");

        var provider = new InMemoryConfigProvider([], []);
        var service = CreateService(provider);

        // Act
        service.UpdateConfiguration(_publishedContentQuery, _friendlyHelper);

        // Assert
        var route = provider.GetConfig().Routes.ShouldHaveSingleItem();
        route.RouteId.ShouldBe("1-route");
        route.ClusterId.ShouldBe("1-cluster");
        route.Match.Path.ShouldBe("/proxy/{**catch-all}");
        var cluster = provider.GetConfig().Clusters.ShouldHaveSingleItem();
        cluster.Destinations!["default"].Address.ShouldBe("https://example.com/api");
    }

    private static ProxyPageYarpConfiguratorService CreateService(InMemoryConfigProvider provider) => new(
        provider,
        A.Fake<IProxyPageYarpConfiguratorNotifierService>(),
        A.Fake<IServiceScopeFactory>(),
        NullLogger<ProxyPageYarpConfiguratorService>.Instance);

    private static Core.Documents.ProxyPage CreateProxyPage(int id, string? destination) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Id).Returns(id);
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.ProxyPage.PropertyAliases.ProxyTo))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(destination);
        return new Core.Documents.ProxyPage(content, A.Fake<IPublishedValueFallback>());
    }
}
