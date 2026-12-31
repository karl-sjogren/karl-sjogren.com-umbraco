using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Web.Common.Routing;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.TagsPage;

public class TagsPageComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        builder.ContentFinders().Append<TagContentFinder>();

        builder.Services.AddSingleton<ITagsPageRequestMatcher, TagsPageRequestMatcher>();
        builder.Services.AddScoped<ICanonicalUrlProvider, TagsPageCanonicalUrlProvider>();

        // Both the request middleware and the route value transformer skip paths with a file extension
        builder.Services.Configure<UmbracoRequestOptions>(options => {
            var handleAsServerSideRequest = options.HandleAsServerSideRequest;
            options.HandleAsServerSideRequest = request =>
                handleAsServerSideRequest(request)
                    || request.HttpContext.RequestServices.GetRequiredService<ITagsPageRequestMatcher>().IsTagDetailsRequest(request);
        });

        builder.Services.AddSingleton<IRoutableDocumentFilter>(serviceProvider =>
            new TagsRoutableDocumentFilter(
                ActivatorUtilities.CreateInstance<RoutableDocumentFilter>(serviceProvider),
                serviceProvider.GetRequiredService<IHttpContextAccessor>(),
                serviceProvider.GetRequiredService<ITagsPageRequestMatcher>()));
    }
}
