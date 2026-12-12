using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Routing;
using UmbracoBlog.Umbraco.Features.NotFoundPage;

namespace UmbracoBlog.Umbraco.Tests.Features.NotFoundPage;

public class NotFoundPageComposerTests {
    [Fact]
    public void Compose_RegistersNotFoundPageContentFinderAsLastChanceFinder() {
        // Arrange
        var services = new ServiceCollection();
        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        // Act
        new NotFoundPageComposer().Compose(builder);

        // Assert
        var descriptor = services.Single(item => item.ServiceType == typeof(IContentLastChanceFinder));
        descriptor.ImplementationType.ShouldBe(typeof(NotFoundPageContentFinder));
    }
}
