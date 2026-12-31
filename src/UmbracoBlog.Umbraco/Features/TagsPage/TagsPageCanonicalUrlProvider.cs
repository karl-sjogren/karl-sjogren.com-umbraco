using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.TagsPage;

public class TagsPageCanonicalUrlProvider : ICanonicalUrlProvider {
    private readonly IFriendlyPublishedContentHelper _friendlyContentHelper;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Type ForType => typeof(Core.Documents.TagsPage);

    public TagsPageCanonicalUrlProvider(IFriendlyPublishedContentHelper friendlyContentHelper, IHttpContextAccessor httpContextAccessor) {
        _friendlyContentHelper = friendlyContentHelper;
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetCanonicalUrl(IPublishedContent publishedContent) {
        var tagSlug = _httpContextAccessor.HttpContext?.GetTagSlug();

        if(!string.IsNullOrWhiteSpace(tagSlug)) {
            tagSlug += "/";
        }

        return _friendlyContentHelper.Url(publishedContent, null, UrlMode.Absolute) + tagSlug;
    }
}
