using System.Xml.Linq;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Services.Navigation;
using UmbracoBlog.Umbraco.Features.BlogFeed;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogFeed;

public class BlogFeedGeneratorTests {
    [Fact]
    public async Task GenerateSitemapXmlAsync_NoEntries_GeneratesFeedMetadataAsync() {
        // Arrange
        var generator = CreateGenerator();
        using var stream = new MemoryStream();

        // Act
        await BlogFeedGenerator.GenerateSitemapXmlAsync(
            [],
            "Karl's blog",
            "https://example.com",
            "Latest posts",
            stream,
            TestCancellationToken);

        // Assert
        var channel = ReadChannel(stream);
        channel.Element("title")!.Value.ShouldBe("Karl's blog");
        channel.Element("description")!.Value.ShouldBe("Latest posts");
        channel.Element("link")!.Value.ShouldBe("https://example.com/");
        channel.Elements("item").ShouldBeEmpty();
    }

    [Fact]
    public async Task GenerateSitemapXmlAsync_Entry_GeneratesExpectedRssItemAsync() {
        // Arrange
        var generator = CreateGenerator();
        using var stream = new MemoryStream();

        var entry = new BlogFeedEntry(
            "C# & Umbraco",
            "https://example.com/posts/csharp",
            new DateTime(2026, 12, 1, 10, 30, 0, DateTimeKind.Utc),
            new DateTime(2026, 12, 2, 22, 45, 0, DateTimeKind.Utc),
            ["Umbraco", "C#"],
            null);

        // Act
        await BlogFeedGenerator.GenerateSitemapXmlAsync(
            [entry],
            "Karl's blog",
            "https://example.com",
            "Latest posts",
            stream,
            TestCancellationToken);

        // Assert
        var channel = ReadChannel(stream);
        var item = channel.Element("item") ?? throw new ShouldAssertException(channel.ToString());
        item.Element("title")!.Value.ShouldBe("C# & Umbraco");
        item.Element("link")!.Value.ShouldBe("https://example.com/posts/csharp");
        item.Element("guid")!.Value.ShouldBe("https://example.com/posts/csharp");
        item.Element("pubDate")!.Value.ShouldBe("Tue, 01 Dec 2026 10:30:00 Z");
        item.Elements("category").Select(category => category.Value).ShouldBe(["Umbraco", "C#"]);
    }

    [Fact]
    public async Task GenerateSitemapXmlAsync_InvalidEntryUrl_ThrowsUriFormatExceptionAsync() {
        // Arrange
        var generator = CreateGenerator();
        using var stream = new MemoryStream();

        var entry = new BlogFeedEntry(
            "Invalid",
            "not a URL",
            DateTime.UnixEpoch,
            DateTime.UnixEpoch,
            [],
            null);

        // Act
        var action = () => BlogFeedGenerator.GenerateSitemapXmlAsync(
            [entry],
            "Karl's blog",
            "https://example.com",
            "Latest posts",
            stream,
            TestCancellationToken);

        // Assert
        await Should.ThrowAsync<UriFormatException>(action);
    }

    private static BlogFeedGenerator CreateGenerator() => new(
        A.Fake<IPublishedContentQuery>(),
        A.Fake<IDocumentNavigationQueryService>(),
        A.Fake<IPublishedContentStatusFilteringService>(),
        A.Fake<IFriendlyPublishedContentHelper>(),
        NullLogger<BlogFeedGenerator>.Instance);

    private static XElement ReadChannel(Stream stream) {
        stream.Position = 0;
        return XDocument.Load(stream).Root!.Element("channel")!;
    }
}
