namespace UmbracoBlog.Umbraco.Features.BlogFeed;

public class BlogFeedMiddleware : IMiddleware {
    private readonly IBlogFeedGenerator _blogFeedGenerator;

    public BlogFeedMiddleware(IBlogFeedGenerator blogFeedGenerator) {
        _blogFeedGenerator = blogFeedGenerator;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next) {
        if(!IsBlogFeedRequest(context.Request)) {
            await next(context);
            return;
        }

        context.Response.ContentType = "application/xml; charset=utf-8";
        await _blogFeedGenerator.GenerateFeedAsync(context.Response.Body, context.RequestAborted);
    }

    internal static bool IsBlogFeedRequest(HttpRequest request) =>
        request.Path.StartsWithSegments("/feed.xml", StringComparison.OrdinalIgnoreCase);
}
