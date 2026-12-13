using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;

namespace UmbracoBlog.Umbraco.Features.TagsPage;

public class TagContentFinder : IContentFinder {
    private readonly IUmbracoContextAccessor _umbracoContextAccessor;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly IDocumentUrlService _documentUrlService;
    private readonly IPublishedContentCache _publishedContentCache;
    private readonly IOptionsMonitor<WebRoutingSettings> _routingSettings;

    public TagContentFinder(
            IUmbracoContextAccessor umbracoContextAccessor,
            IHttpContextAccessor httpContextAccessor,
            IDocumentUrlService documentUrlService,
            IPublishedContentCache publishedContentCache,
            IOptionsMonitor<WebRoutingSettings> routingSettings) {
        _umbracoContextAccessor = umbracoContextAccessor;
        _httpContextAccessor = httpContextAccessor;
        _documentUrlService = documentUrlService;
        _publishedContentCache = publishedContentCache;
        _routingSettings = routingSettings;
    }

    public Task<bool> TryFindContent(IPublishedRequestBuilder request) {
        var httpContext = _httpContextAccessor.HttpContext;
        if(httpContext == null || !_umbracoContextAccessor.TryGetUmbracoContext(out var umbracoContext)
                || (request.Domain == null && _routingSettings.CurrentValue.UseStrictDomainMatching)) {
            return Task.FromResult(false);
        }

        if(!TagsPagePath.TrySplit(request.AbsolutePathDecoded, request.Domain, out var parentPath, out var tag)) {
            return Task.FromResult(false);
        }

        var key = _documentUrlService.GetDocumentKeyByRoute(parentPath, request.Culture, request.Domain?.ContentId, umbracoContext.InPreviewMode);
        if(key == null) {
            return Task.FromResult(false);
        }

        var content = _publishedContentCache.GetById(umbracoContext.InPreviewMode, key.Value);
        if(content?.ContentType.Alias != Core.Documents.TagsPage.ModelTypeAlias) {
            return Task.FromResult(false);
        }

        request.SetPublishedContent(content);
        httpContext.SetTagSlug(tag);
        return Task.FromResult(true);
    }
}
