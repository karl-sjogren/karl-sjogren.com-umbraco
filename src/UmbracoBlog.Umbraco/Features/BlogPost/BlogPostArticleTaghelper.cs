using Microsoft.AspNetCore.Razor.TagHelpers;
using Schema.NET;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;

namespace UmbracoBlog.Umbraco.Features.BlogPost;

[HtmlTargetElement("schema-blog-post-article", TagStructure = TagStructure.WithoutEndTag, Attributes = "post")]
public class BlogPostArticleTaghelper : TagHelper {
    private readonly IUmbracoContextFactory _umbracoContextFactory;
    private readonly IDocumentNavigationQueryService _documentNavigationQueryService;
    private readonly ILogger<BlogPostArticleTaghelper> _logger;

    public BlogPostArticleTaghelper(
            IUmbracoContextFactory umbracoContextFactory,
            IDocumentNavigationQueryService documentNavigationQueryService,
            ILogger<BlogPostArticleTaghelper> logger) {
        _umbracoContextFactory = umbracoContextFactory;
        _documentNavigationQueryService = documentNavigationQueryService;
        _logger = logger;
    }

    [HtmlAttributeName("post")]
    public Core.Documents.BlogPost BlogPost { get; set; } = default!;

    public override void Process(TagHelperContext context, TagHelperOutput output) {
        output.TagName = null;

        var article = new Article {
            Headline = BlogPost.MainHeading ?? string.Empty,
            DatePublished = BlogPost.PublishDate,
            DateModified = BlogPost.UpdateDate,
        };

        var startPage = GetStartPage();
        if(startPage is not null) {
            var siteSettings = startPage
                .SiteSettings?
                .OfType<Core.Elements.SiteSettingsElement>()
                .FirstOrDefault();

            if(siteSettings is not null) {
                article.Author = new Person {
                    Name = siteSettings.SiteOwner ?? string.Empty
                };
            }
        }

        output.TagMode = TagMode.StartTagAndEndTag;
        output.TagName = "script";
        output.Attributes.Add("type", "application/ld+json");
        output.Content.SetHtmlContent(article.ToString());
    }

    private Core.Documents.StartPage? GetStartPage() {
        using var contextRef = _umbracoContextFactory.EnsureUmbracoContext();

        if(!_documentNavigationQueryService.TryGetRootKeys(out var rootKeys)) {
            _logger.LogWarning("No root keys found for the document navigation query service.");
            return null;
        }

        var startPage = contextRef.UmbracoContext.Content.GetById(rootKeys.FirstOrDefault()) as Core.Documents.StartPage;
        if(startPage is null) {
            _logger.LogWarning("Start page not found for published content with ID {PublishedContentId}", rootKeys.FirstOrDefault());
        }

        return startPage;
    }
}
