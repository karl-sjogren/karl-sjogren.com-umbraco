using System.Globalization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.Documents.Composites;
using UmbracoBlog.Core.Elements;
using UmbracoBlog.Core.ViewModels;
using UmbracoBlog.Umbraco.TagHelpers;

namespace UmbracoBlog.Umbraco.Tests.TagHelpers;

public class OpenGraphTagHelperTests {
    private const string _canonicalUrl = "https://example.com/page";

    private readonly IFriendlyPublishedContentHelper _friendlyPublishedContentHelper = A.Fake<IFriendlyPublishedContentHelper>();
    private readonly IImageHelper _imageHelper = A.Fake<IImageHelper>();

    [Fact]
    public async Task ProcessAsync_ContentNotProvided_RemovesTagWithoutOutputAsync() {
        // Arrange
        var tagHelper = CreateTagHelper(null);
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
    }

    [Fact]
    public async Task ProcessAsync_ViewContextMissing_RemovesTagWithoutOutputAsync() {
        // Arrange
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(CreatePlainContent("Page")));
        tagHelper.ViewContext = null;
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
    }

    [Fact]
    public async Task ProcessAsync_NonSeoContent_RendersWebsiteTagsAsync() {
        // Arrange
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(CreatePlainContent("Plain page")));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBe(ToLines(
            "<meta property=\"og:title\" content=\"Plain page\" />",
            $"<meta property=\"og:url\" content=\"{_canonicalUrl}\" />",
            "<meta property=\"og:locale\" content=\"en_US\" />",
            "<meta property=\"og:type\" content=\"website\" />",
            "<meta name=\"twitter:card\" content=\"summary_large_image\" />"));
    }

    [Fact]
    public async Task ProcessAsync_SeoContentWithTitleAndDescription_RendersSeoValuesAsync() {
        // Arrange
        var content = CreateSeoContent("Page name", "SEO title", "SEO description");
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(content));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"og:title\" content=\"SEO title\" />");
        html.ShouldContain("<meta property=\"og:description\" content=\"SEO description\" />");
        html.ShouldNotContain("Page name");
        html.ShouldNotContain("og:image");
    }

    [Fact]
    public async Task ProcessAsync_SeoContentWithoutSeoTitle_FallsBackToNameAsync() {
        // Arrange
        var content = CreateSeoContent("Page name", "", " ");
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(content));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"og:title\" content=\"Page name\" />");
        html.ShouldNotContain("og:description");
    }

    [Fact]
    public async Task ProcessAsync_ValuesContainHtml_EncodesValuesAsync() {
        // Arrange
        var content = CreateSeoContent("Page", "Tom & \"Jerry\"", "<b>Bold</b>");
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(content, CreateSiteSettings("Karl's <blog>"), "https://example.com/?a=1&b=2"));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"og:title\" content=\"Tom &amp; &quot;Jerry&quot;\" />");
        html.ShouldContain("<meta property=\"og:description\" content=\"&lt;b&gt;Bold&lt;/b&gt;\" />");
        html.ShouldContain("<meta property=\"og:url\" content=\"https://example.com/?a=1&amp;b=2\" />");
        html.ShouldContain("<meta property=\"og:site_name\" content=\"Karl&#39;s &lt;blog&gt;\" />");
    }

    [Fact]
    public async Task ProcessAsync_SeoImageWithDimensions_RendersImageTagsAsync() {
        // Arrange
        var image = CreateMedia();
        A.CallTo(() => _friendlyPublishedContentHelper.MediaUrl(image, A<string?>._, UrlMode.Absolute, A<string>._!))
            .Returns("https://example.com/media/image.jpg");
        A.CallTo(() => _imageHelper.GetImageDimensions(image))
            .Returns((1200, 630));

        var content = CreateSeoContent("Page", "Title", "", image);
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(content));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"og:image\" content=\"https://example.com/media/image.jpg\" />");
        html.ShouldContain("<meta property=\"og:image:width\" content=\"1200\" />");
        html.ShouldContain("<meta property=\"og:image:height\" content=\"630\" />");
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1200, 0)]
    [InlineData(0, 630)]
    public async Task ProcessAsync_SeoImageWithoutDimensions_OmitsDimensionTagsAsync(int width, int height) {
        // Arrange
        var image = CreateMedia();
        A.CallTo(() => _friendlyPublishedContentHelper.MediaUrl(image, A<string?>._, UrlMode.Absolute, A<string>._!))
            .Returns("https://example.com/media/image.jpg");
        A.CallTo(() => _imageHelper.GetImageDimensions(image))
            .Returns((width, height));

        var content = CreateSeoContent("Page", "Title", "", image);
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(content));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"og:image\" content=\"https://example.com/media/image.jpg\" />");
        html.ShouldNotContain("og:image:width");
        html.ShouldNotContain("og:image:height");
    }

    [Fact]
    public async Task ProcessAsync_NoSeoImage_UsesDefaultSeoImageFromSiteSettingsAsync() {
        // Arrange
        var defaultImage = CreateMedia();
        A.CallTo(() => _friendlyPublishedContentHelper.MediaUrl(defaultImage, A<string?>._, UrlMode.Absolute, A<string>._!))
            .Returns("https://example.com/media/default.jpg");

        var content = CreateSeoContent("Page", "Title", "");
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(content, CreateSiteSettings("Site", defaultImage)));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.Content.GetContent().ShouldContain("<meta property=\"og:image\" content=\"https://example.com/media/default.jpg\" />");
    }

    [Fact]
    public async Task ProcessAsync_SeoImageAndDefaultSeoImage_PrefersSeoImageAsync() {
        // Arrange
        var image = CreateMedia();
        var defaultImage = CreateMedia();
        A.CallTo(() => _friendlyPublishedContentHelper.MediaUrl(image, A<string?>._, UrlMode.Absolute, A<string>._!))
            .Returns("https://example.com/media/image.jpg");

        var content = CreateSeoContent("Page", "Title", "", image);
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(content, CreateSiteSettings("Site", defaultImage)));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.Content.GetContent().ShouldContain("<meta property=\"og:image\" content=\"https://example.com/media/image.jpg\" />");
        A.CallTo(() => _friendlyPublishedContentHelper.MediaUrl(defaultImage, A<string?>._, A<UrlMode>._, A<string>._!)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ProcessAsync_NonSeoContent_IgnoresDefaultSeoImageAsync() {
        // Arrange
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(CreatePlainContent("Page"), CreateSiteSettings("Site", CreateMedia())));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.Content.GetContent().ShouldNotContain("og:image");
    }

    [Fact]
    public async Task ProcessAsync_SiteSettingsWithSiteName_RendersSiteNameAsync() {
        // Arrange
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(CreatePlainContent("Page"), CreateSiteSettings("My site")));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.Content.GetContent().ShouldContain("<meta property=\"og:site_name\" content=\"My site\" />");
    }

    [Fact]
    public async Task ProcessAsync_BlogPost_RendersArticleTagsAsync() {
        // Arrange
        var blogPost = CreateBlogPost(
            "Blog post",
            new DateTime(2026, 6, 1, 12, 30, 15, DateTimeKind.Utc),
            new DateTime(2026, 7, 2, 8, 5, 0, DateTimeKind.Utc),
            ["dotnet", "umbraco"]);
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(blogPost));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"og:title\" content=\"Blog post\" />");
        html.ShouldContain("<meta property=\"og:type\" content=\"article\" />");
        html.ShouldContain("<meta property=\"article:published_time\" content=\"2026-06-01T12:30:15Z\" />");
        html.ShouldContain("<meta property=\"article:modified_time\" content=\"2026-07-02T08:05:00Z\" />");
        html.ShouldContain("<meta property=\"article:tag\" content=\"dotnet\" />");
        html.ShouldContain("<meta property=\"article:tag\" content=\"umbraco\" />");
        html.ShouldNotContain("content=\"website\"");
    }

    [Fact]
    public async Task ProcessAsync_BlogPostWithoutModifiedDateOrTags_OmitsThoseTagsAsync() {
        // Arrange
        var blogPost = CreateBlogPost("Blog post", new DateTime(2026, 6, 1, 12, 30, 15, DateTimeKind.Utc));
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(blogPost));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"article:published_time\" content=\"2026-06-01T12:30:15Z\" />");
        html.ShouldNotContain("article:modified_time");
        html.ShouldNotContain("article:tag");
    }

    [Fact]
    public async Task ProcessAsync_CultureWithOtherTimeSeparator_FormatsDatesInvariantlyAsync() {
        // Arrange
        var culture = (CultureInfo)CultureInfo.InvariantCulture.Clone();
        culture.DateTimeFormat.TimeSeparator = ".";
        culture.DateTimeFormat.DateSeparator = "/";

        var blogPost = CreateBlogPost(
            "Blog post",
            new DateTime(2026, 6, 1, 12, 30, 15, DateTimeKind.Utc),
            new DateTime(2026, 7, 2, 8, 5, 0, DateTimeKind.Utc));
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(blogPost));
        var output = CreateOutput();

        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = culture;

        // Act
        try {
            await tagHelper.ProcessAsync(CreateContext(), output);
        } finally {
            CultureInfo.CurrentCulture = originalCulture;
        }

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<meta property=\"article:published_time\" content=\"2026-06-01T12:30:15Z\" />");
        html.ShouldContain("<meta property=\"article:modified_time\" content=\"2026-07-02T08:05:00Z\" />");
    }

    [Fact]
    public async Task ProcessAsync_BlogPostWithMinValueModifiedDate_OmitsModifiedTimeAsync() {
        // Arrange
        var blogPost = CreateBlogPost("Blog post", new DateTime(2026, 6, 1, 12, 30, 15, DateTimeKind.Utc), DateTime.MinValue);
        var tagHelper = CreateTagHelper(CreateLayoutViewModel(blogPost));
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.Content.GetContent().ShouldNotContain("article:modified_time");
    }

    private OpenGraphTagHelper CreateTagHelper(LayoutViewModel? model) =>
        new(_friendlyPublishedContentHelper, _imageHelper) {
            Content = model,
            ViewContext = new ViewContext()
        };

    private static LayoutViewModel CreateLayoutViewModel(IPublishedContent content, SiteSettingsElement? siteSettings = null, string canonicalUrl = _canonicalUrl) =>
        new() {
            MetaTitle = content.Name,
            Url = "/page",
            CanonicalUrl = canonicalUrl,
            SiteSettings = siteSettings,
            CopyrightYear = 2026,
            Content = content
        };

    private static IPublishedContent CreatePlainContent(string name) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns(name);
        return content;
    }

    private static IPublishedContent CreateSeoContent(string name, string seoTitle, string seoDescription, MediaWithCrops? seoImage = null) {
        var content = A.Fake<IPublishedContent>(options => options.Implements<ISeoComposite>());
        A.CallTo(() => content.Name).Returns(name);

        var seoContent = (ISeoComposite)content;
        A.CallTo(() => seoContent.SeoTitle).Returns(seoTitle);
        A.CallTo(() => seoContent.SeoDescription).Returns(seoDescription);
        A.CallTo(() => seoContent.SeoImage).Returns(seoImage);
        return content;
    }

    private static Core.Documents.BlogPost CreateBlogPost(string name, DateTime publishDate, DateTime? modifiedDate = null, IEnumerable<string>? tags = null) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns(name);
        A.CallTo(() => content.GetProperty(A<string>._)).Returns(null);
        SetPropertyValue(content, Core.Documents.BlogPost.PropertyAliases.PublishDate, publishDate);

        if(modifiedDate is not null) {
            SetPropertyValue(content, Core.Documents.BlogPost.PropertyAliases.ModifiedDate, modifiedDate);
        }

        if(tags is not null) {
            SetPropertyValue(content, Core.Documents.BlogPost.PropertyAliases.Tags, tags);
        }

        return new Core.Documents.BlogPost(content, A.Fake<IPublishedValueFallback>());
    }

    private static SiteSettingsElement CreateSiteSettings(string siteName, MediaWithCrops? defaultSeoImage = null) {
        var element = A.Fake<IPublishedElement>();
        A.CallTo(() => element.GetProperty(A<string>._)).Returns(null);
        SetPropertyValue(element, SiteSettingsElement.PropertyAliases.SiteName, siteName);

        if(defaultSeoImage is not null) {
            SetPropertyValue(element, SiteSettingsElement.PropertyAliases.DefaultSeoImage, defaultSeoImage);
        }

        return new SiteSettingsElement(element, A.Fake<IPublishedValueFallback>());
    }

    private static void SetPropertyValue(IPublishedElement element, string alias, object value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => element.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }

    private static MediaWithCrops CreateMedia() =>
        new(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>(),
            A.Fake<ImageCropperValue>());

    private static string ToLines(params string[] lines) =>
        string.Concat(lines.Select(line => line + Environment.NewLine));

    private static TagHelperContext CreateContext() =>
        new([], new Dictionary<object, object>(), "test");

    private static TagHelperOutput CreateOutput() =>
        new(
            "open-graph",
            [],
            (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));
}
