using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Web.Common.Routing;
using UmbracoBlog.Umbraco.Features.Sitemaps;

namespace UmbracoBlog.Umbraco.Tests.Features.Sitemaps;

public class SitemapComposerTests {
    [Fact]
    public void Compose_RegistersSitemapServices_WithExpectedLifetimes() {
        // Arrange
        var services = new ServiceCollection();
        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        var composer = new SitemapComposer();

        // Act
        composer.Compose(builder);

        // Assert
        services
            .Single(descriptor => descriptor.ServiceType == typeof(ISitemapGenerator))
            .Lifetime
            .ShouldBe(ServiceLifetime.Scoped);
        services
            .Single(descriptor => descriptor.ServiceType == typeof(SitemapMiddleware))
            .Lifetime
            .ShouldBe(ServiceLifetime.Transient);
    }

    [Theory]
    [InlineData("/SITEMAP.XML", true)]
    [InlineData("/other.xml", true)]
    [InlineData("/asset.xml", false)]
    public void Compose_OptsSitemapIntoServerSideRequests_WithoutOverridingExistingRules(string path, bool expected) {
        // Arrange
        var services = new ServiceCollection();
        services.Configure<UmbracoRequestOptions>(options =>
            options.HandleAsServerSideRequest = request => request.Path == "/other.xml");

        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        new SitemapComposer().Compose(builder);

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
