using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.Pagination;

namespace UmbracoBlog.Umbraco.Features.StartPage;

public class StartPageCanonicalUrlProvider : ICanonicalUrlProvider {
    private readonly IFriendlyPublishedContentHelper _friendlyContentHelper;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Type ForType => typeof(Core.Documents.StartPage);

    public StartPageCanonicalUrlProvider(IFriendlyPublishedContentHelper friendlyContentHelper, IHttpContextAccessor httpContextAccessor) {
        _friendlyContentHelper = friendlyContentHelper;
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetCanonicalUrl(IPublishedContent publishedContent) {
        var pageNumber = _httpContextAccessor.HttpContext?.GetCurrentPage();
        if(pageNumber > 1) {
            return _friendlyContentHelper.Url(publishedContent, null, UrlMode.Absolute) + "page-" + pageNumber.Value + "/";
        }

        return _friendlyContentHelper.Url(publishedContent, null, UrlMode.Absolute);
    }
}
