using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoBlog.Core.Contracts;

public interface ICanonicalUrlGenerator {
    string GetCanonicalUrl(IPublishedContent publishedContent);
}
