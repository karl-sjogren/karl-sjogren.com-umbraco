using Microsoft.Extensions.DependencyInjection;
using UmbracoBlog.Umbraco.Features.BlogPost;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogPost;

public class BlogPostComposerTests {
    [Fact]
    public void Compose_RegistersSimilarPostsServiceAsScoped() {
        // Arrange
        var services = new ServiceCollection();
        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        var composer = new BlogPostComposer();

        // Act
        composer.Compose(builder);

        // Assert
        var descriptor = services.Single(item => item.ServiceType == typeof(IBlogPostSimilarPostsService));
        descriptor.ImplementationType.ShouldBe(typeof(BlogPostSimilarPostsService));
        descriptor.Lifetime.ShouldBe(ServiceLifetime.Scoped);
    }
}
