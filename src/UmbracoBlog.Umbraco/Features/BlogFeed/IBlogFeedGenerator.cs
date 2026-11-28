namespace UmbracoBlog.Umbraco.Features.BlogFeed;

public interface IBlogFeedGenerator {
    Task GenerateFeedAsync(Stream stream, CancellationToken cancellationToken);
}
