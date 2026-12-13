using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;

namespace UmbracoBlog.Umbraco.Features.TagsPage;

// Resolves a request the same way TagContentFinder does, but runs before Umbraco has
// created a published request so it can be used to opt paths with a dot into routing
public class TagsPageRequestMatcher : ITagsPageRequestMatcher {
    private readonly IDocumentUrlService _documentUrlService;
    private readonly IPublishedContentCache _publishedContentCache;
    private readonly IDomainCache _domainCache;
    private readonly IOptionsMonitor<WebRoutingSettings> _routingSettings;

    public TagsPageRequestMatcher(
            IDocumentUrlService documentUrlService,
            IPublishedContentCache publishedContentCache,
            IDomainCache domainCache,
            IOptionsMonitor<WebRoutingSettings> routingSettings) {
        _documentUrlService = documentUrlService;
        _publishedContentCache = publishedContentCache;
        _domainCache = domainCache;
        _routingSettings = routingSettings;
    }

    public bool IsTagDetailsRequest(HttpRequest request) {
        var uri = new Uri(request.GetEncodedUrl());
        var domain = DomainUtilities.SelectDomain(_domainCache.GetAll(false), uri, defaultCulture: _domainCache.DefaultCulture);
        if(domain is null && _routingSettings.CurrentValue.UseStrictDomainMatching) {
            return false;
        }

        if(!TagsPagePath.TrySplit(request.Path.Value ?? string.Empty, domain, out var parentPath, out _)) {
            return false;
        }

        var key = _documentUrlService.GetDocumentKeyByRoute(parentPath, domain?.Culture, domain?.ContentId, false);
        if(key is null) {
            return false;
        }

        var content = _publishedContentCache.GetById(false, key.Value);
        return content?.ContentType.Alias == Core.Documents.TagsPage.ModelTypeAlias;
    }
}
