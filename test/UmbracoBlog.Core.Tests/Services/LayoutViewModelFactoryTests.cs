using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Documents.Composites;
using UmbracoBlog.Core.Elements;
using UmbracoBlog.Core.Services;

namespace UmbracoBlog.Core.Tests.Services;

public class LayoutViewModelFactoryTests {
    private readonly IFriendlyPublishedContentHelper _friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();

    private readonly TimeProvider _timeProvider = new FakeTimeProvider(
        new DateTimeOffset(2026, 12, 2, 22, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Create_SeoContent_CopiesMetadataAndSiteSettings() {
        var content = A.Fake<IPublishedContent>(options => options.Implements<ISeoComposite>());
        var seoContent = (ISeoComposite)content;
        A.CallTo(() => content.Name).Returns("Test page");
        A.CallTo(() => seoContent.SeoTitle).Returns("SEO title");
        A.CallTo(() => seoContent.SeoDescription).Returns("SEO description");
        A.CallTo(() => seoContent.BlockSearchEngineIndexing).Returns(true);
        A.CallTo(() => _friendlyHelper.Url(content, A<string?>._, UrlMode.Default))
            .Returns("/test");
        A.CallTo(() => _friendlyHelper.Url(content, null, UrlMode.Absolute))
            .Returns("https://example.com/test");
        var siteSettings = CreateSiteSettings();
        var startPage = CreateStartPage(siteSettings);
        A.CallTo(() => _friendlyHelper.AncestorsOrSelf(content))
            .Returns([startPage, content]);
        var factory = CreateFactory();
        var viewModel = new object();

        var result = factory.Create(viewModel, content);

        result.ViewModel.ShouldBeSameAs(viewModel);
        result.MetaTitle.ShouldBe("Test page");
        result.SeoTitle.ShouldBe("SEO title");
        result.MetaDescription.ShouldBe("SEO description");
        result.BlockSearchEngineIndexing.ShouldBeTrue();
        result.Url.ShouldBe("/test");
        result.CanonicalUrl.ShouldBe("https://example.com/test");
        result.SiteSettings.ShouldBeSameAs(siteSettings);
        result.CopyrightYear.ShouldBe(2026);
    }

    [Fact]
    public void Create_NonSeoContentAndNoStartPage_UsesDefaults() {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns("Plain page");
        var factory = CreateFactory();

        var result = factory.Create(new object(), content);

        result.MetaTitle.ShouldBe("Plain page");
        result.SeoTitle.ShouldBeNull();
        result.MetaDescription.ShouldBeNull();
        result.BlockSearchEngineIndexing.ShouldBeFalse();
        result.SiteSettings.ShouldBeNull();
    }

    [Fact]
    public void Create_MultipleSiteSettings_ThrowsInvalidOperationException() {
        var content = A.Fake<IPublishedContent>();
        var startPage = CreateStartPage(CreateSiteSettings(), CreateSiteSettings());
        A.CallTo(() => _friendlyHelper.AncestorsOrSelf(content))
            .Returns([startPage]);

        var action = () => CreateFactory().Create(new object(), content);

        action.ShouldThrow<InvalidOperationException>();
    }

    private LayoutViewModelFactory CreateFactory() => new(
        _friendlyHelper,
        A.Fake<IDocumentNavigationQueryService>(),
        A.Fake<IUmbracoContextFactory>(),
        _timeProvider,
        NullLogger<LayoutViewModelFactory>.Instance);

    private static Core.Documents.StartPage CreateStartPage(params SiteSettingsElement[] siteSettings) {
        var content = A.Fake<IPublishedContent>();
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.StartPage.PropertyAliases.SiteSettings))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(siteSettings);
        return new Core.Documents.StartPage(content, A.Fake<IPublishedValueFallback>());
    }

    private static SiteSettingsElement CreateSiteSettings() =>
        new(
            A.Fake<IPublishedElement>(),
            A.Fake<IPublishedValueFallback>());
}
