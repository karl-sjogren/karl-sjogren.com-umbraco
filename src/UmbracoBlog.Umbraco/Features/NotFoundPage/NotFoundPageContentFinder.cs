using Umbraco.Cms.Core.Routing;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.NotFoundPage;

public class NotFoundPageContentFinder : IContentLastChanceFinder {
    private readonly IServiceScopeFactory _serviceScopeFactory;
    private readonly ILogger<NotFoundPageContentFinder> _logger;

    public NotFoundPageContentFinder(
            IServiceScopeFactory serviceScopeFactory,
            ILogger<NotFoundPageContentFinder> logger) {
        _serviceScopeFactory = serviceScopeFactory;
        _logger = logger;
    }

    public Task<bool> TryFindContent(IPublishedRequestBuilder request) {
        using var scope = _serviceScopeFactory.CreateScope();
        var siteSettingsHelper = scope.ServiceProvider.GetRequiredService<ISiteSettingsHelper>();

        var siteSettings = siteSettingsHelper.GetSiteSettings();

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
