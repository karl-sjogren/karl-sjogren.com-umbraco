using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Core.Services;

public class CanonicalUrlGenerator : ICanonicalUrlGenerator {
    private readonly IEnumerable<ICanonicalUrlProvider> _canonicalUrlProviders;
    private readonly IFriendlyPublishedContentHelper _friendlyContentHelper;

    public CanonicalUrlGenerator(IEnumerable<ICanonicalUrlProvider> canonicalUrlProviders, IFriendlyPublishedContentHelper friendlyContentHelper) {
        _canonicalUrlProviders = canonicalUrlProviders;
        _friendlyContentHelper = friendlyContentHelper;
    }

    public string GetCanonicalUrl(IPublishedContent publishedContent) {
        var provider = _canonicalUrlProviders.FirstOrDefault(p => p.ForType == publishedContent.GetType());
        if(provider is not null) {
            return provider.GetCanonicalUrl(publishedContent);
        }

        return _friendlyContentHelper.Url(publishedContent, null, UrlMode.Absolute);
    }
}
