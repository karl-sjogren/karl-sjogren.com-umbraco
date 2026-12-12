using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Web.Common.Routing;
using UmbracoBlog.Umbraco.Features.BlogFeed;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogFeed;

public class BlogFeedComposerTests {
    [Fact]
    public void Compose_RegistersFeedServices_WithExpectedLifetimes() {
        // Arrange
        var services = new ServiceCollection();
        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        var composer = new BlogFeedComposer();

        // Act
        composer.Compose(builder);

        // Assert
        services
            .Single(descriptor => descriptor.ServiceType == typeof(IBlogFeedGenerator))
            .Lifetime
            .ShouldBe(ServiceLifetime.Scoped);
        services
            .Single(descriptor => descriptor.ServiceType == typeof(BlogFeedMiddleware))
            .Lifetime
            .ShouldBe(ServiceLifetime.Transient);
    }

    [Theory]
    [InlineData("/FEED.XML", true)]
    [InlineData("/other.xml", true)]
    [InlineData("/asset.xml", false)]
    public void Compose_OptsFeedIntoServerSideRequests_WithoutOverridingExistingRules(string path, bool expected) {
        // Arrange
        var services = new ServiceCollection();
        services.Configure<UmbracoRequestOptions>(options =>
            options.HandleAsServerSideRequest = request => request.Path == "/other.xml");

        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        new BlogFeedComposer().Compose(builder);

        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<UmbracoRequestOptions>>().Value;
        var context = new DefaultHttpContext();
        context.Request.Path = path;

        // Act
        var result = options.HandleAsServerSideRequest(context.Request);

        // Assert
        result.ShouldBe(expected);
    }
}
