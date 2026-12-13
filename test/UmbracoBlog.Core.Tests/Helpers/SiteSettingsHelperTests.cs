using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Elements;
using UmbracoBlog.Core.Helpers;

namespace UmbracoBlog.Core.Tests.Helpers;

public class SiteSettingsHelperTests {
    private readonly IUmbracoContextFactory _umbracoContextFactory = A.Fake<IUmbracoContextFactory>();
    private readonly IUmbracoContextAccessor _umbracoContextAccessor = A.Fake<IUmbracoContextAccessor>();
    private readonly IUmbracoContext _umbracoContext = A.Fake<IUmbracoContext>();
    private readonly IPublishedContentCache _contentCache = A.Fake<IPublishedContentCache>();
    private readonly IDocumentNavigationQueryService _navigationQueryService = A.Fake<IDocumentNavigationQueryService>();
    private readonly Guid _rootKey = Guid.NewGuid();

    public SiteSettingsHelperTests() {
        A.CallTo(() => _umbracoContext.Content).Returns(_contentCache);
        A.CallTo(() => _umbracoContextFactory.EnsureUmbracoContext())
            .ReturnsLazily(() => new UmbracoContextReference(_umbracoContext, false, _umbracoContextAccessor));

        IEnumerable<Guid> rootKeys = [];
        A.CallTo(() => _navigationQueryService.TryGetRootKeys(out rootKeys))
            .Returns(true)
            .AssignsOutAndRefParameters(new[] { _rootKey });
    }

    [Fact]
    public void GetSiteSettings_StartPageWithSiteSettings_ReturnsSiteSettings() {
        // Arrange
        var siteSettings = CreateSiteSettings();
        SetupStartPage(siteSettings);

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeSameAs(siteSettings);
    }

    [Fact]
    public void GetSiteSettings_SiteSettingsNotFirstElement_ReturnsSiteSettings() {
        // Arrange
        var siteSettings = CreateSiteSettings();
        SetupStartPage(A.Fake<IPublishedElement>(), siteSettings);

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeSameAs(siteSettings);
    }

    [Fact]
    public void GetSiteSettings_MultipleSiteSettings_ReturnsFirst() {
        // Arrange
        var first = CreateSiteSettings();
        SetupStartPage(first, CreateSiteSettings());

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeSameAs(first);
    }

    [Fact]
    public void GetSiteSettings_StartPage_LooksUpFirstRootKey() {
        // Arrange
        var otherKey = Guid.NewGuid();
        IEnumerable<Guid> rootKeys = [];
        A.CallTo(() => _navigationQueryService.TryGetRootKeys(out rootKeys))
            .Returns(true)
            .AssignsOutAndRefParameters(new[] { _rootKey, otherKey });

        SetupStartPage(CreateSiteSettings());

        var helper = CreateHelper();

        // Act
        helper.GetSiteSettings();

        // Assert
        A.CallTo(() => _contentCache.GetById(_rootKey)).MustHaveHappenedOnceExactly();
        A.CallTo(() => _contentCache.GetById(otherKey)).MustNotHaveHappened();
    }

    [Fact]
    public void GetSiteSettings_NoRootKeys_ReturnsNull() {
        // Arrange
        IEnumerable<Guid> rootKeys = [];
        A.CallTo(() => _navigationQueryService.TryGetRootKeys(out rootKeys))
            .Returns(false)
            .AssignsOutAndRefParameters(Array.Empty<Guid>());

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeNull();
        A.CallTo(() => _contentCache.GetById(A<Guid>._)).MustNotHaveHappened();
    }

    [Fact]
    public void GetSiteSettings_RootContentMissing_ReturnsNull() {
        // Arrange
        A.CallTo(() => _contentCache.GetById(_rootKey)).Returns(null);

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public void GetSiteSettings_RootIsNotStartPage_ReturnsNull() {
        // Arrange
        A.CallTo(() => _contentCache.GetById(_rootKey)).Returns(A.Fake<IPublishedContent>());

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public void GetSiteSettings_NoSiteSettings_ReturnsNull() {
        // Arrange
        SetupStartPage();

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeNull();
    }

    [Fact]
    public void GetSiteSettings_OnlyOtherElements_ReturnsNull() {
        // Arrange
        SetupStartPage(A.Fake<IPublishedElement>());

        var helper = CreateHelper();

        // Act
        var result = helper.GetSiteSettings();

        // Assert
        result.ShouldBeNull();
    }

    private SiteSettingsHelper CreateHelper() =>
        new(
            _umbracoContextFactory,
            _navigationQueryService,
            NullLogger<SiteSettingsHelper>.Instance);

    private void SetupStartPage(params IPublishedElement[] siteSettings) {
        var content = A.Fake<IPublishedContent>();
        if(siteSettings.Length > 0) {
            SetupProperty(content, Core.Documents.StartPage.PropertyAliases.SiteSettings, siteSettings);
        }

        var startPage = new Core.Documents.StartPage(content, A.Fake<IPublishedValueFallback>());
        A.CallTo(() => _contentCache.GetById(_rootKey)).Returns(startPage);
    }

    private static SiteSettingsElement CreateSiteSettings() =>
        new(
            A.Fake<IPublishedElement>(),
            A.Fake<IPublishedValueFallback>());

    private static void SetupProperty(IPublishedElement element, string alias, object value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => element.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }
}
