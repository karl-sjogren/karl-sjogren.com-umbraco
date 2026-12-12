using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Umbraco.Features.Pagination;

namespace UmbracoBlog.Umbraco.Tests.Features.Pagination;

public class PaginationContentFinderTests {
    private readonly IUmbracoContextAccessor _contextAccessor = A.Fake<IUmbracoContextAccessor>();
    private readonly IUmbracoContext _umbracoContext = A.Fake<IUmbracoContext>();
    private readonly DefaultHttpContext _httpContext = new();
    private readonly IDocumentUrlService _documentUrlService = A.Fake<IDocumentUrlService>();
    private readonly IPublishedContentCache _contentCache = A.Fake<IPublishedContentCache>();
    private readonly IOptionsMonitor<WebRoutingSettings> _routingSettings = A.Fake<IOptionsMonitor<WebRoutingSettings>>();
    private readonly Guid _pageKey = Guid.NewGuid();

    public PaginationContentFinderTests() {
        IUmbracoContext? context = null;
        A.CallTo(() => _contextAccessor.TryGetUmbracoContext(out context))
            .Returns(true)
            .AssignsOutAndRefParameters(_umbracoContext);
        A.CallTo(() => _routingSettings.CurrentValue).Returns(new WebRoutingSettings());
    }

    [Theory]
    [InlineData("/blog/page-2", "/blog", 2)]
    [InlineData("/blog/PAGE-3/", "/blog", 3)]
    [InlineData("/page-4", "/", 4)]
    public async Task TryFindContent_PaginationRoute_SetsContentAndPageAsync(string path, string parentPath, int pageNumber) {
        // Arrange
        var page = SetupPage(parentPath);

        var request = CreateRequest(path);
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeTrue();
        request.PublishedContent.ShouldBeSameAs(page);
        _httpContext.GetCurrentPage().ShouldBe(pageNumber);
        _httpContext.IsPaginationRequest().ShouldBeTrue();
    }

    [Fact]
    public async Task TryFindContent_DomainPath_ResolvesRelativeToDomainAsync() {
        // Arrange
        var page = SetupPage("/blog", 42, "sv-SE");

        var request = CreateRequest("/sv/blog/page-2");
        request.SetDomain(new DomainAndUri(
            new Domain(1, "example.com/sv", 42, "sv-SE", false, 0), request.Uri));

        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeTrue();
        request.PublishedContent.ShouldBeSameAs(page);
        _httpContext.GetCurrentPage().ShouldBe(2);
    }

    [Theory]
    [InlineData("/blog")]
    [InlineData("/blog/page")]
    [InlineData("/blog/page-")]
    [InlineData("/blog/page-two")]
    [InlineData("/blog/page-2/extra")]
    [InlineData("/blog/page-2147483648")]
    public async Task TryFindContent_InvalidPageRoute_DoesNotHandleRequestAsync(string path) {
        // Arrange
        var request = CreateRequest(path);
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
        _httpContext.IsPaginationRequest().ShouldBeFalse();
    }

    [Fact]
    public async Task TryFindContent_HttpContextUnavailable_DoesNotHandleRequestAsync() {
        // Arrange
        var request = CreateRequest("/blog/page-2");
        var finder = new PaginationContentFinder(
            _contextAccessor,
            new HttpContextAccessor(),
            _documentUrlService,
            _contentCache,
            _routingSettings,
            NullLogger<PaginationContentFinder>.Instance);

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
    }

    [Fact]
    public async Task TryFindContent_UmbracoContextUnavailable_DoesNotHandleRequestAsync() {
        // Arrange
        IUmbracoContext? context = null;
        A.CallTo(() => _contextAccessor.TryGetUmbracoContext(out context))
            .Returns(false);

        var request = CreateRequest("/blog/page-2");
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
    }

    [Fact]
    public async Task TryFindContent_StrictDomainMatchingWithoutDomain_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _routingSettings.CurrentValue)
            .Returns(new WebRoutingSettings { UseStrictDomainMatching = true });

        var request = CreateRequest("/blog/page-2");
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
    }

    [Fact]
    public async Task TryFindContent_ParentRouteDoesNotResolve_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _documentUrlService.GetDocumentKeyByRoute(
                "/blog",
                A<string?>._,
                A<int?>._,
                A<bool>._))
            .Returns((Guid?)null);

        var request = CreateRequest("/blog/page-2");
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
    }

    [Fact]
    public async Task TryFindContent_ResolvedContentIsMissing_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _documentUrlService.GetDocumentKeyByRoute(
                "/blog",
                A<string?>._,
                A<int?>._,
                A<bool>._))
            .Returns(_pageKey);
        A.CallTo(() => _contentCache.GetById(false, _pageKey))
            .Returns((IPublishedContent?)null);

        var request = CreateRequest("/blog/page-2");
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        _httpContext.IsPaginationRequest().ShouldBeFalse();
    }

    [Fact]
    public async Task TryFindContent_Preview_UsesPreviewRoutesAndContentAsync() {
        // Arrange
        A.CallTo(() => _umbracoContext.InPreviewMode).Returns(true);
        var page = SetupPage("/blog", preview: true);

        var request = CreateRequest("/blog/page-2");
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeTrue();
        request.PublishedContent.ShouldBeSameAs(page);
    }

    [Theory]
    [InlineData("page-0", 0)]
    [InlineData("PAGE-42", 42)]
    [InlineData("pages-2", null)]
    [InlineData("page--2", null)]
    public void ParsePagePath_Value_ReturnsExpectedPage(string value, int? expected) {
        // Arrange
        var finder = CreateFinder();

        // Act
        var result = finder.ParsePagePath(value);

        // Assert
        result.ShouldBe(expected);
    }

    private PaginationContentFinder CreateFinder() => new(
        _contextAccessor,
        new HttpContextAccessor { HttpContext = _httpContext },
        _documentUrlService,
        _contentCache,
        _routingSettings,
        NullLogger<PaginationContentFinder>.Instance);

    private IPublishedContent SetupPage(string route, int? domainId = null, string? culture = null, bool preview = false) {
        var page = A.Fake<IPublishedContent>();
        A.CallTo(() => _documentUrlService.GetDocumentKeyByRoute(route, culture, domainId, preview))
            .Returns(_pageKey);
        A.CallTo(() => _contentCache.GetById(preview, _pageKey))
            .Returns(page);
        return page;
    }

    private static PublishedRequestBuilder CreateRequest(string path) =>
        new(new Uri("https://example.com" + path), A.Fake<ITemplateService>());
}
