using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Services.Navigation;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Umbraco.Features.NotFoundPage;

namespace UmbracoBlog.Umbraco.Tests.Features.NotFoundPage;

public class NotFoundPageContentFinderTests {
    private readonly IUmbracoContextFactory _umbracoContextFactory = A.Fake<IUmbracoContextFactory>();
    private readonly IUmbracoContextAccessor _umbracoContextAccessor = A.Fake<IUmbracoContextAccessor>();
    private readonly IUmbracoContext _umbracoContext = A.Fake<IUmbracoContext>();
    private readonly IPublishedContentCache _contentCache = A.Fake<IPublishedContentCache>();
    private readonly IDocumentNavigationQueryService _navigationQueryService = A.Fake<IDocumentNavigationQueryService>();
    private readonly Guid _rootKey = Guid.NewGuid();

    public NotFoundPageContentFinderTests() {
        A.CallTo(() => _umbracoContext.Content).Returns(_contentCache);
        A.CallTo(() => _umbracoContextFactory.EnsureUmbracoContext())
            .ReturnsLazily(() => new UmbracoContextReference(_umbracoContext, false, _umbracoContextAccessor));

        IEnumerable<Guid> rootKeys = [];
        A.CallTo(() => _navigationQueryService.TryGetRootKeys(out rootKeys))
            .Returns(true)
            .AssignsOutAndRefParameters(new[] { _rootKey });
    }

    [Fact]
    public async Task TryFindContent_NotFoundPageConfigured_SetsContentAndStatusAsync() {
        // Arrange
        var notFoundPage = CreateNotFoundPage();
        SetupStartPage(CreateSiteSettings(notFoundPage));

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeTrue();
        request.PublishedContent.ShouldBeSameAs(notFoundPage);
        request.ResponseStatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task TryFindContent_SiteSettingsNotFirstElement_UsesSiteSettingsElementAsync() {
        // Arrange
        var notFoundPage = CreateNotFoundPage();
        SetupStartPage(A.Fake<IPublishedElement>(), CreateSiteSettings(notFoundPage));

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeTrue();
        request.PublishedContent.ShouldBeSameAs(notFoundPage);
    }

    [Fact]
    public async Task TryFindContent_NoRootKeys_DoesNotHandleRequestAsync() {
        // Arrange
        IEnumerable<Guid> rootKeys = [];
        A.CallTo(() => _navigationQueryService.TryGetRootKeys(out rootKeys))
            .Returns(false)
            .AssignsOutAndRefParameters(Array.Empty<Guid>());

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_RootContentMissing_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _contentCache.GetById(_rootKey)).Returns(null);

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_RootIsNotStartPage_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _contentCache.GetById(_rootKey)).Returns(A.Fake<IPublishedContent>());

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_NoSiteSettings_DoesNotHandleRequestAsync() {
        // Arrange
        SetupStartPage();

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_SiteSettingsWithoutNotFoundPage_DoesNotHandleRequestAsync() {
        // Arrange
        SetupStartPage(CreateSiteSettings(null));

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_PickedPageIsNotNotFoundPage_DoesNotHandleRequestAsync() {
        // Arrange
        SetupStartPage(CreateSiteSettings(A.Fake<IPublishedContent>()));

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    private NotFoundPageContentFinder CreateFinder() =>
        new(
            _umbracoContextFactory,
            _navigationQueryService,
            NullLogger<NotFoundPageContentFinder>.Instance);

    private void SetupStartPage(params IPublishedElement[] siteSettings) {
        var content = A.Fake<IPublishedContent>();
        if(siteSettings.Length > 0) {
            SetupProperty(content, Core.Documents.StartPage.PropertyAliases.SiteSettings, siteSettings);
        }

        var startPage = new Core.Documents.StartPage(content, A.Fake<IPublishedValueFallback>());
        A.CallTo(() => _contentCache.GetById(_rootKey)).Returns(startPage);
    }

    private static Core.Elements.SiteSettingsElement CreateSiteSettings(IPublishedContent? notFoundPage) {
        var element = A.Fake<IPublishedElement>();
        if(notFoundPage is not null) {
            SetupProperty(element, Core.Elements.SiteSettingsElement.PropertyAliases.NotFoundPage, notFoundPage);
        }

        return new Core.Elements.SiteSettingsElement(element, A.Fake<IPublishedValueFallback>());
    }

    private static Core.Documents.NotFoundPage CreateNotFoundPage() =>
        new(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());

    private static void SetupProperty(IPublishedElement element, string alias, object value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => element.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }

    private static PublishedRequestBuilder CreateRequest() =>
        new(new Uri("https://example.com/missing-page"), A.Fake<ITemplateService>());
}
