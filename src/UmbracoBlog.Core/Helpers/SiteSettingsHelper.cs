using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.Documents;
using UmbracoBlog.Core.Elements;

namespace UmbracoBlog.Core.Helpers;

public class SiteSettingsHelper : ISiteSettingsHelper {
    private readonly IUmbracoContextFactory _umbracoContextFactory;
    private readonly IDocumentNavigationQueryService _documentNavigationQueryService;
    private readonly ILogger<SiteSettingsHelper> _logger;

    public SiteSettingsHelper(
            IUmbracoContextFactory umbracoContextFactory,
            IDocumentNavigationQueryService documentNavigationQueryService,
            ILogger<SiteSettingsHelper> logger) {
        _umbracoContextFactory = umbracoContextFactory;
        _documentNavigationQueryService = documentNavigationQueryService;
        _logger = logger;
    }

    /// <inheritdoc />
    public SiteSettingsElement? GetSiteSettings() {
        var startPage = GetStartPage();
        if(startPage is null) {
            return null;
        }

        var siteSettings = startPage
            .SiteSettings?
            .OfType<SiteSettingsElement>()
            .FirstOrDefault();

        if(siteSettings is null) {
            _logger.LogWarning("Site settings not found on the start page.");
        }

        return siteSettings;
    }

    private StartPage? GetStartPage() {
        using var contextRef = _umbracoContextFactory.EnsureUmbracoContext();

        if(!_documentNavigationQueryService.TryGetRootKeys(out var rootKeys)) {
            _logger.LogWarning("No root keys found for the document navigation query service.");
            return null;
        }

        var startPage = contextRef.UmbracoContext.Content.GetById(rootKeys.FirstOrDefault()) as StartPage;
        if(startPage is null) {
            _logger.LogWarning("Start page not found for published content with ID {PublishedContentId}.", rootKeys.FirstOrDefault());
        }

        return startPage;
    }
}
