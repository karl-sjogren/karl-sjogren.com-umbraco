using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.Pagination;

namespace UmbracoBlog.Umbraco.Features.SearchPage;

public class SearchPageCanonicalUrlProvider : ICanonicalUrlProvider {
    private readonly IFriendlyPublishedContentHelper _friendlyContentHelper;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public Type ForType => typeof(Core.Documents.SearchPage);

    public SearchPageCanonicalUrlProvider(IFriendlyPublishedContentHelper friendlyContentHelper, IHttpContextAccessor httpContextAccessor) {
        _friendlyContentHelper = friendlyContentHelper;
        _httpContextAccessor = httpContextAccessor;
    }

    public string GetCanonicalUrl(IPublishedContent publishedContent) {
        var searchQuery = _httpContextAccessor.HttpContext?.Request.Query["query"].ToString();
        if(!string.IsNullOrWhiteSpace(searchQuery)) {
            searchQuery = "?query=" + searchQuery;
        }

        var pageNumber = _httpContextAccessor.HttpContext?.GetCurrentPage();
        if(pageNumber > 1) {
            return _friendlyContentHelper.Url(publishedContent, null, UrlMode.Absolute) + "page-" + pageNumber.Value + "/" + searchQuery;
        }

        return _friendlyContentHelper.Url(publishedContent, null, UrlMode.Absolute) + searchQuery;
    }
}
