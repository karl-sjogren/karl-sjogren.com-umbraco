using UmbracoBlog.Core.Elements;

namespace UmbracoBlog.Umbraco.Features.BlogFeed;

public record BlogFeedEntry(string Title, string Url, DateTime PublishDate, DateTime LastModified, string[] Categories, PostAuthorElement? Author);
