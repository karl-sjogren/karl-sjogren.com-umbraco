using Umbraco.Cms.Core.Routing;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.NotFoundPage;

public class NotFoundPageContentFinder : IContentLastChanceFinder {
    private readonly ISiteSettingsHelper _siteSettingsHelper;
    private readonly ILogger<NotFoundPageContentFinder> _logger;

    public NotFoundPageContentFinder(
            ISiteSettingsHelper siteSettingsHelper,
            ILogger<NotFoundPageContentFinder> logger) {
        _siteSettingsHelper = siteSettingsHelper;
        _logger = logger;
    }

    public Task<bool> TryFindContent(IPublishedRequestBuilder request) {
        var siteSettings = _siteSettingsHelper.GetSiteSettings();

        if(siteSettings is null) {
            return Task.FromResult(false);
        }

        var notFoundPage = siteSettings.NotFoundPage as Core.Documents.NotFoundPage;

        if(notFoundPage is not null) {
            request.SetPublishedContent(notFoundPage);
            request.SetResponseStatus(404);

            return Task.FromResult(true);
        }

        return Task.FromResult(false);
    }
}
