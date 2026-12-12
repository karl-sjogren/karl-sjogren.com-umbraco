using Microsoft.AspNetCore.Http;
using UmbracoBlog.Umbraco.Features.BlogFeed;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogFeed;

public class BlogFeedMiddlewareTests {
    [Theory]
    [InlineData("/feed.xml", true)]
    [InlineData("/FEED.XML", true)]
    [InlineData("/feed.xml/", true)]
    [InlineData("/feed.xml/child", true)]
    [InlineData("/feed.xml.backup", false)]
    [InlineData("/other.xml", false)]
    public void IsBlogFeedRequest_Path_ReturnsExpectedResult(string path, bool expected) {
        // Arrange
        var context = new DefaultHttpContext();
        context.Request.Path = path;

        // Act
        var result = BlogFeedMiddleware.IsBlogFeedRequest(context.Request);

        // Assert
        result.ShouldBe(expected);
    }

    [Fact]
    public async Task InvokeAsync_OtherRequest_PassesThroughAsync() {
        // Arrange
        var generator = A.Fake<IBlogFeedGenerator>();
        var middleware = new BlogFeedMiddleware(generator);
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
        A.CallTo(() => generator.GenerateFeedAsync(A<Stream>._, A<CancellationToken>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public async Task InvokeAsync_FeedRequest_GeneratesFeedAsync() {
        // Arrange
        var generator = A.Fake<IBlogFeedGenerator>();
        var middleware = new BlogFeedMiddleware(generator);
        var context = new DefaultHttpContext();
        context.Request.Path = "/feed.xml";

        var calledNext = false;

        // Act
        await middleware.InvokeAsync(context, _ => {
            calledNext = true;
            return Task.CompletedTask;
        });

        // Assert
        calledNext.ShouldBeFalse();
        context.Response.ContentType.ShouldBe("application/xml; charset=utf-8");
        A.CallTo(() => generator.GenerateFeedAsync(context.Response.Body, context.RequestAborted))
            .MustHaveHappenedOnceExactly();
    }
}
