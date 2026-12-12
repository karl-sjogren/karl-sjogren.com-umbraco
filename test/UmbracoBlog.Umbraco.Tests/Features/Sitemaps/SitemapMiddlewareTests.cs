using Microsoft.AspNetCore.Http;
using UmbracoBlog.Umbraco.Features.Sitemaps;

namespace UmbracoBlog.Umbraco.Tests.Features.Sitemaps;

public class SitemapMiddlewareTests {
    [Theory]
    [InlineData("/sitemap.xml", true)]
    [InlineData("/SITEMAP.XML", true)]
    [InlineData("/sitemap.xml/", true)]
    [InlineData("/sitemap.xml/child", true)]
    [InlineData("/sitemap.xml.backup", false)]
    [InlineData("/other.xml", false)]
    public void IsSitemapRequest_ExpectedPath_ReturnsExpectedResult(string path, bool expected) {
        // Arrange
        var context = new DefaultHttpContext();
        context.Request.Path = path;

        // Act
        var result = SitemapMiddleware.IsSitemapRequest(context.Request);

        // Assert
        result.ShouldBe(expected);
    }

    [Fact]
    public async Task InvokeAsync_OtherRequest_PassesThroughWithoutUmbracoContextAsync() {
        // Arrange
        var generator = A.Fake<ISitemapGenerator>();
        var middleware = new SitemapMiddleware(generator);

        var context = new DefaultHttpContext();
        context.Request.Path = "/asset.xml";
        var calledNext = false;

        // Act
        await middleware.InvokeAsync(context, _ => {
            calledNext = true;
            return Task.CompletedTask;
        });

        // Assert
        calledNext.ShouldBeTrue();
        A.CallTo(() => generator.GenerateSitemapAsync(A<Stream>._, A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task InvokeAsync_SitemapRequestWithContext_GeneratesSitemapAsync() {
        // Arrange
        var generator = A.Fake<ISitemapGenerator>();
        var middleware = new SitemapMiddleware(generator);

        var context = new DefaultHttpContext();
        context.Request.Path = "/sitemap.xml";
        var calledNext = false;

        // Act
        await middleware.InvokeAsync(context, _ => {
            calledNext = true;
            return Task.CompletedTask;
        });

        // Assert
        calledNext.ShouldBeFalse();
        context.Response.ContentType.ShouldBe("application/xml; charset=utf-8");
        A.CallTo(() => generator.GenerateSitemapAsync(context.Response.Body, context.RequestAborted)).MustHaveHappenedOnceExactly();
    }
}
