using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Web.Common.ApplicationBuilder;
using Umbraco.Cms.Web.Common.Routing;

namespace UmbracoBlog.Umbraco.Features.BlogFeed;

public class BlogFeedComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        builder.Services.AddScoped<IBlogFeedGenerator, BlogFeedGenerator>();
        builder.Services.AddTransient<BlogFeedMiddleware>();

        // Configure the request options to handle feed requests as server-side requests
        builder.Services.Configure<UmbracoRequestOptions>(options => {
            var handleAsServerSideRequest = options.HandleAsServerSideRequest;
            options.HandleAsServerSideRequest = request =>
                BlogFeedMiddleware.IsBlogFeedRequest(request) || handleAsServerSideRequest(request);
        });

        builder.Services.Configure<UmbracoPipelineOptions>(options => {
            options.AddFilter(new UmbracoPipelineFilter(
                "BlogFeedMiddleware",
                postRouting: app => app.UseMiddleware<BlogFeedMiddleware>()
            ));
        });
    }
}
