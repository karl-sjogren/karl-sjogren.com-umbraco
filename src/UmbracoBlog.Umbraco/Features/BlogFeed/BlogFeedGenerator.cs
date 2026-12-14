using System.ServiceModel.Syndication;
using System.Text;
using System.Xml;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services.Navigation;
using UmbracoBlog.Core.Documents.Composites;
using UmbracoBlog.Core.Elements;

namespace UmbracoBlog.Umbraco.Features.BlogFeed;

public class BlogFeedGenerator : IBlogFeedGenerator {
    private readonly IPublishedContentQuery _publishedContentQuery;
    private readonly IDocumentNavigationQueryService _documentNavigationQueryService;
    private readonly IPublishedContentStatusFilteringService _publishedContentStatusFilteringService;
    private readonly IFriendlyPublishedContentHelper _friendlyPublishedContentHelper;
    private readonly ILogger<BlogFeedGenerator> _logger;

    private readonly string[] _allowedModelAliases = [
        Core.Documents.BlogPost.ModelTypeAlias
    ];

    public BlogFeedGenerator(
            IPublishedContentQuery publishedContentQuery,
            IDocumentNavigationQueryService documentNavigationQueryService,
            IPublishedContentStatusFilteringService publishedContentStatusFilteringService,
            IFriendlyPublishedContentHelper friendlyPublishedContentHelper,
            ILogger<BlogFeedGenerator> logger) {
        _publishedContentQuery = publishedContentQuery;
        _documentNavigationQueryService = documentNavigationQueryService;
        _publishedContentStatusFilteringService = publishedContentStatusFilteringService;
        _friendlyPublishedContentHelper = friendlyPublishedContentHelper;
        _logger = logger;
    }

    public async Task GenerateFeedAsync(Stream stream, CancellationToken cancellationToken) {
        var entries = new List<BlogFeedEntry>();

        var pages = _publishedContentQuery
            .ContentAtRoot()
            .SelectMany(root => root.DescendantsOrSelf(
                _documentNavigationQueryService,
                _publishedContentStatusFilteringService))
            .Where(page => _allowedModelAliases.Contains(page.ContentType.Alias) && page.IsPublished())
            .Where(page => {
                if(page is ISeoComposite seoPage) {
                    return !seoPage.BlockSearchEngineIndexing;
                }

                return true;
            })
            .OfType<Core.Documents.BlogPost>()
            .Select(page => new BlogFeedEntry(
                page.Name,
                _friendlyPublishedContentHelper.Url(page, mode: UrlMode.Absolute),
                page.PublishDate,
                page.ModifiedDate ?? page.UpdateDate,
                page.Tags?.ToArray() ?? [],
                page.Author?.FirstOrDefault() as PostAuthorElement
            ))
            .OrderByDescending(entry => entry.PublishDate);

        var startPage = GetStartPage();
        if(startPage is null) {
            return;
        }

        var siteSettings = GetSiteSettings(startPage);

        await GenerateSitemapXmlAsync(
            pages,
            siteSettings?.SiteName ?? "Blog Feed",
            _friendlyPublishedContentHelper.Url(startPage, mode: UrlMode.Absolute),
            siteSettings?.SiteTagline ?? "Latest blog posts",
            stream,
            cancellationToken
        );
    }

    private SiteSettingsElement? GetSiteSettings(Core.Documents.StartPage startPage) {
        return startPage.SiteSettings?.OfType<SiteSettingsElement>().SingleOrDefault();
    }

    private Core.Documents.StartPage? GetStartPage() {
        var startPage = _publishedContentQuery.ContentAtRoot().OfType<Core.Documents.StartPage>().FirstOrDefault();
        if(startPage is null) {
            _logger.LogWarning("Start page not found.");
        }

        return startPage;
    }

    internal static async Task GenerateSitemapXmlAsync(IEnumerable<BlogFeedEntry> entries, string siteName, string siteUrl, string siteDescription, Stream stream, CancellationToken cancellationToken) {
        var settings = new XmlWriterSettings {
            Indent = true,
            CloseOutput = false,
            Encoding = Encoding.UTF8,
            OmitXmlDeclaration = false,
            NewLineHandling = NewLineHandling.Entitize,
            ConformanceLevel = ConformanceLevel.Document,
            Async = true
        };

        var syndicationItems = new List<SyndicationItem>();
        foreach(var entry in entries) {
            var item = new SyndicationItem() {
                Title = new TextSyndicationContent(entry.Title),
                Links = { new SyndicationLink(new Uri(entry.Url), "alternate", null, null, 0) },
                PublishDate = entry.PublishDate.ToUniversalTime(),
                LastUpdatedTime = entry.LastModified.ToUniversalTime(),
                Id = entry.Url
            };

            if(entry.Author is not null) {
                item.Authors.Add(new SyndicationPerson(entry.Author.Email, entry.Author.FullName, entry.Author.Website));
            }

            foreach(var category in entry.Categories) {
                item.Categories.Add(new SyndicationCategory(category));
            }

            syndicationItems.Add(item);
        }

        var feed = new SyndicationFeed(
            siteName,
            siteDescription,
            new Uri(siteUrl),
            syndicationItems
        );

        using var memoryStream = new MemoryStream();
        using(var writer = XmlWriter.Create(memoryStream, settings)) {
            var formatter = new Rss20FeedFormatter(feed, serializeExtensionsAsAtom: false);
            formatter.WriteTo(writer);
            await writer.FlushAsync();
        }

        memoryStream.Position = 0;
        await memoryStream.CopyToAsync(stream, cancellationToken);
    }
}
