using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;

namespace UmbracoBlog.Umbraco.Features.NotFoundPage;

public class NotFoundPageContentFinder : IContentLastChanceFinder {
    private readonly IUmbracoContextFactory _umbracoContextFactory;
    private readonly IDocumentNavigationQueryService _documentNavigationQueryService;
    private readonly ILogger<NotFoundPageContentFinder> _logger;

    public NotFoundPageContentFinder(
            IUmbracoContextFactory umbracoContextFactory,
            IDocumentNavigationQueryService documentNavigationQueryService,
            ILogger<NotFoundPageContentFinder> logger) {
        _umbracoContextFactory = umbracoContextFactory;
        _documentNavigationQueryService = documentNavigationQueryService;
        _logger = logger;
    }

    public Task<bool> TryFindContent(IPublishedRequestBuilder request) {
        var startPage = GetStartPage();

        if(startPage == null) {
            return Task.FromResult(false);
        }

        var notFoundPage = startPage
            .SiteSettings?
            .OfType<Core.Elements.SiteSettingsElement>()
            .FirstOrDefault()?
            .NotFoundPage as Core.Documents.NotFoundPage;

        if(notFoundPage is not null) {
            request.SetPublishedContent(notFoundPage);
            request.SetResponseStatus(404);

            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }

    private Core.Documents.StartPage? GetStartPage() {
        using var contextRef = _umbracoContextFactory.EnsureUmbracoContext();

        if(!_documentNavigationQueryService.TryGetRootKeys(out var rootKeys)) {
            _logger.LogWarning("No root keys found for the document navigation query service.");
            return null;
        }

        var startPage = contextRef.UmbracoContext.Content.GetById(rootKeys.FirstOrDefault()) as Core.Documents.StartPage;
        if(startPage is null) {
            _logger.LogWarning("Start page not found for published content with ID {PublishedContentId}", rootKeys.FirstOrDefault());
        }

        return startPage;
    }
}
