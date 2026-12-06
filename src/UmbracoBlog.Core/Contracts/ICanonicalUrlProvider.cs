using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoBlog.Core.Contracts;

public interface ICanonicalUrlProvider {
    Type ForType { get; }

    string GetCanonicalUrl(IPublishedContent publishedContent);
}
