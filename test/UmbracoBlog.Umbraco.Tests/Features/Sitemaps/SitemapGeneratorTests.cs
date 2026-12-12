using Shorthand.UmbracoHelpers;
using System.Xml.Linq;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Services.Navigation;
using UmbracoBlog.Umbraco.Features.Sitemaps;

namespace UmbracoBlog.Umbraco.Tests.Features.Sitemaps;

public class SitemapGeneratorTests {
    [Fact]
    public async Task GenerateSitemapXml_WhenCalledWithoutEntries_GeneratesEmptySitemapAsync() {
        // Arrange
        var publishedContentQuery = A.Dummy<IPublishedContentQuery>();
        var documentNavigationQueryService = A.Dummy<IDocumentNavigationQueryService>();
        var publishedContentStatusFilteringService = A.Dummy<IPublishedContentStatusFilteringService>();
        var friendlyPublishedContentHelper = A.Dummy<IFriendlyPublishedContentHelper>();

        var service = new SitemapGenerator(publishedContentQuery, documentNavigationQueryService, publishedContentStatusFilteringService, friendlyPublishedContentHelper, new FakeTimeProvider(), NullLogger<SitemapGenerator>.Instance);

        var stream = new MemoryStream();
        var entries = Array.Empty<SitemapEntry>();

        // Act
        await service.GenerateSitemapXmlAsync(entries, stream, TestCancellationToken);

        // Assert
        stream.Position = 0;
        using var streamReader = new StreamReader(stream);
        var sitemapXml = await streamReader.ReadToEndAsync(TestCancellationToken);
        sitemapXml.ShouldBe("""
<?xml version="1.0" encoding="utf-8"?>
<!--Generated at 2000-01-01T00:00:00Z.-->
<urlset xmlns:xhtml="http://www.w3.org/1999/xhtml" xmlns="http://www.sitemaps.org/schemas/sitemap/0.9" />
""", StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public async Task GenerateSitemapXml_WhenCalledWithCompleteEntry_GeneratesExpectedSitemapAsync() {
        // Arrange
        var publishedContentQuery = A.Dummy<IPublishedContentQuery>();
        var documentNavigationQueryService = A.Dummy<IDocumentNavigationQueryService>();
        var publishedContentStatusFilteringService = A.Dummy<IPublishedContentStatusFilteringService>();
        var friendlyPublishedContentHelper = A.Dummy<IFriendlyPublishedContentHelper>();

        var service = new SitemapGenerator(publishedContentQuery, documentNavigationQueryService, publishedContentStatusFilteringService, friendlyPublishedContentHelper, new FakeTimeProvider(), NullLogger<SitemapGenerator>.Instance);

        var stream = new MemoryStream();
        var entries = new SitemapEntry[] {
            new("https://doofenshmirtz.inc/posts/platypus-problems", new DateTime(2026, 11, 24, 22, 38, 00, DateTimeKind.Utc))
        };

        // Act
        await service.GenerateSitemapXmlAsync(entries, stream, TestCancellationToken);

        // Assert
        stream.Position = 0;
        using var streamReader = new StreamReader(stream);
        var sitemapXml = await streamReader.ReadToEndAsync(TestCancellationToken);
        sitemapXml.ShouldBe("""
<?xml version="1.0" encoding="utf-8"?>
<!--Generated at 2000-01-01T00:00:00Z.-->
<urlset xmlns:xhtml="http://www.w3.org/1999/xhtml" xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
  <url>
    <loc>https://doofenshmirtz.inc/posts/platypus-problems</loc>
    <lastmod>2026-11-24T22:38:00+00:00</lastmod>
  </url>
</urlset>
""", StringCompareShould.IgnoreLineEndings);
    }

    [Fact]
    public async Task GenerateSitemapXml_UrlContainsXmlCharacters_EscapesUrlAsync() {
        // Arrange
        var service = CreateService();
        using var stream = new MemoryStream();
        var entries = new SitemapEntry[] {
            new("https://example.com/search?term=one&category=two", new DateTime(2026, 11, 24, 22, 38, 00, DateTimeKind.Utc))
        };

        // Act
        await service.GenerateSitemapXmlAsync(entries, stream, TestCancellationToken);

        // Assert
        var document = ReadDocument(stream);
        var sitemapNamespace = XNamespace.Get("http://www.sitemaps.org/schemas/sitemap/0.9");
        document
            .Root!
            .Element(sitemapNamespace + "url")!
            .Element(sitemapNamespace + "loc")!
            .Value
            .ShouldBe("https://example.com/search?term=one&category=two");
    }

    [Fact]
    public async Task GenerateSitemapXml_CancellationRequested_StopsBeforeWritingEntriesAsync() {
        // Arrange
        var service = CreateService();
        using var stream = new MemoryStream();
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();

        // Act
        await service.GenerateSitemapXmlAsync(
            [new SitemapEntry("https://example.com/first", DateTime.UnixEpoch)],
            stream,
            cancellationTokenSource.Token);

        // Assert
        var document = ReadDocument(stream);
        document.Root!.Elements().ShouldBeEmpty();
    }

    [Fact]
    public async Task GenerateSitemapXml_MoreThanFiftyThousandEntries_WritesOnlyMaximumAsync() {
        // Arrange
        var service = CreateService();
        using var stream = new MemoryStream();
        var entries = Enumerable.Range(1, 50_001)
            .Select(index => new SitemapEntry($"https://example.com/{index}", DateTime.UnixEpoch));

        // Act
        await service.GenerateSitemapXmlAsync(entries, stream, TestCancellationToken);

        // Assert
        var document = ReadDocument(stream);
        document.Root!.Elements().Count().ShouldBe(50_000);
    }

    private static SitemapGenerator CreateService() {
        var publishedContentQuery = A.Dummy<IPublishedContentQuery>();
        var documentNavigationQueryService = A.Dummy<IDocumentNavigationQueryService>();
        var publishedContentStatusFilteringService = A.Dummy<IPublishedContentStatusFilteringService>();
        var friendlyPublishedContentHelper = A.Dummy<IFriendlyPublishedContentHelper>();

        return new SitemapGenerator(
            publishedContentQuery,
            documentNavigationQueryService,
            publishedContentStatusFilteringService,
            friendlyPublishedContentHelper,
            new FakeTimeProvider(),
            NullLogger<SitemapGenerator>.Instance);
    }

    private static XDocument ReadDocument(Stream stream) {
        stream.Position = 0;
        return XDocument.Load(stream);
    }
}
