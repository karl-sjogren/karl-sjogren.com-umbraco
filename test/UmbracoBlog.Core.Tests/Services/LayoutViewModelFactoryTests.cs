using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.Documents.Composites;
using UmbracoBlog.Core.Elements;
using UmbracoBlog.Core.Services;

namespace UmbracoBlog.Core.Tests.Services;

public class LayoutViewModelFactoryTests {
    private readonly TimeProvider _timeProvider = new FakeTimeProvider(
        new DateTimeOffset(2026, 12, 2, 22, 0, 0, TimeSpan.Zero));

    [Fact]
    public void Create_SeoContent_CopiesMetadataAndSiteSettings() {
        // Arrange
        var content = A.Fake<IPublishedContent>(options => options.Implements<ISeoComposite>());
        A.CallTo(() => content.Name).Returns("Test page");

        var seoContent = (ISeoComposite)content;
        A.CallTo(() => seoContent.SeoTitle).Returns("SEO title");
        A.CallTo(() => seoContent.SeoDescription).Returns("SEO description");
        A.CallTo(() => seoContent.BlockSearchEngineIndexing).Returns(true);

        var friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();
        A.CallTo(() => friendlyHelper.Url(content, A<string?>._, UrlMode.Default))
            .Returns("/test");

        var canonicalUrlGenerator = A.Fake<ICanonicalUrlGenerator>();
        A.CallTo(() => canonicalUrlGenerator.GetCanonicalUrl(content))
            .Returns("https://example.com/test/");

        var siteSettings = CreateSiteSettings();
        var startPage = CreateStartPage(siteSettings);
        A.CallTo(() => friendlyHelper.AncestorsOrSelf(content))
            .Returns([startPage, content]);

        var factory = new LayoutViewModelFactory(
            friendlyHelper,
            canonicalUrlGenerator,
            _timeProvider,
            NullLogger<LayoutViewModelFactory>.Instance);

        var viewModel = new object();

        // Act
        var result = factory.Create(viewModel, content);

        // Assert
        result.ViewModel.ShouldBeSameAs(viewModel);
        result.MetaTitle.ShouldBe("Test page");
        result.SeoTitle.ShouldBe("SEO title");
        result.MetaDescription.ShouldBe("SEO description");
        result.BlockSearchEngineIndexing.ShouldBeTrue();
        result.Url.ShouldBe("/test");
        result.CanonicalUrl.ShouldBe("https://example.com/test/");
        result.SiteSettings.ShouldBeSameAs(siteSettings);
        result.CopyrightYear.ShouldBe(2026);
        result.Content.ShouldBeSameAs(content);
    }

    [Fact]
    public void Create_NonSeoContentAndNoStartPage_UsesDefaults() {
        // Arrange
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns("Plain page");

        var friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();

        var factory = new LayoutViewModelFactory(
            friendlyHelper,
            A.Fake<ICanonicalUrlGenerator>(),
            _timeProvider,
            NullLogger<LayoutViewModelFactory>.Instance);

        // Act
        var result = factory.Create(new object(), content);

        // Assert
        result.MetaTitle.ShouldBe("Plain page");
        result.SeoTitle.ShouldBeNull();
        result.MetaDescription.ShouldBeNull();
        result.BlockSearchEngineIndexing.ShouldBeFalse();
        result.SiteSettings.ShouldBeNull();
    }

    [Fact]
    public void Create_MultipleSiteSettings_ThrowsInvalidOperationException() {
        // Arrange
        var content = A.Fake<IPublishedContent>();
        var startPage = CreateStartPage(CreateSiteSettings(), CreateSiteSettings());

        var friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();
        A.CallTo(() => friendlyHelper.AncestorsOrSelf(content))
            .Returns([startPage]);

        var factory = new LayoutViewModelFactory(
            friendlyHelper,
            A.Fake<ICanonicalUrlGenerator>(),
            _timeProvider,
            NullLogger<LayoutViewModelFactory>.Instance);

        // Act
        var action = () => factory.Create(new object(), content);

        // Assert
        action.ShouldThrow<InvalidOperationException>();
    }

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
