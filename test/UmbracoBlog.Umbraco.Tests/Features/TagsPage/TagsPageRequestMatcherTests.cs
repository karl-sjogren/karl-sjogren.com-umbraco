using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Configuration.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PublishedCache;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagsPageRequestMatcherTests {
    private readonly IDocumentUrlService _documentUrlService = A.Fake<IDocumentUrlService>();
    private readonly IPublishedContentCache _contentCache = A.Fake<IPublishedContentCache>();
    private readonly IDomainCache _domainCache = A.Fake<IDomainCache>();
    private readonly IOptionsMonitor<WebRoutingSettings> _routingSettings = A.Fake<IOptionsMonitor<WebRoutingSettings>>();
    private readonly Guid _pageKey = Guid.NewGuid();

    public TagsPageRequestMatcherTests() {
        A.CallTo(() => _domainCache.GetAll(A<bool>._)).Returns([]);
        A.CallTo(() => _routingSettings.CurrentValue).Returns(new WebRoutingSettings());
    }

    [Theory]
    [InlineData("/tags/schema.org", "/tags")]
    [InlineData("/tags/cool-tag/", "/tags")]
    [InlineData("/nested/topics/schema.org", "/nested/topics")]
    public void IsTagDetailsRequest_ParentIsTagsPage_ReturnsTrue(string path, string parentPath) {
        // Arrange
        SetupPage(parentPath, Core.Documents.TagsPage.ModelTypeAlias);

        var matcher = CreateMatcher();

        // Act
        var result = matcher.IsTagDetailsRequest(CreateRequest(path));

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsTagDetailsRequest_ParentIsNotTagsPage_ReturnsFalse() {
        // Arrange
        SetupPage("/css", "contentPage");

        var matcher = CreateMatcher();

        // Act
        var result = matcher.IsTagDetailsRequest(CreateRequest("/css/main.css"));

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void IsTagDetailsRequest_ParentDoesNotResolve_ReturnsFalse() {
        // Arrange
        var matcher = CreateMatcher();

        // Act
        var result = matcher.IsTagDetailsRequest(CreateRequest("/favicon.ico"));

        // Assert
        result.ShouldBeFalse();
        A.CallTo(() => _contentCache.GetById(A<bool>._, A<Guid>._)).MustNotHaveHappened();
    }

    [Fact]
    public void IsTagDetailsRequest_RootPath_ReturnsFalse() {
        // Arrange
        var matcher = CreateMatcher();

        // Act
        var result = matcher.IsTagDetailsRequest(CreateRequest("/"));

        // Assert
        result.ShouldBeFalse();
        A.CallTo(() => _documentUrlService.GetDocumentKeyByRoute(A<string>._, A<string?>._, A<int?>._, A<bool>._)).MustNotHaveHappened();
    }

    [Fact]
    public void IsTagDetailsRequest_DomainPath_ResolvesRelativeToDomain() {
        // Arrange
        A.CallTo(() => _domainCache.GetAll(A<bool>._)).Returns([new Domain(1, "example.com/sv", 42, "sv-SE", false, 0)]);
        SetupPage("/tags", Core.Documents.TagsPage.ModelTypeAlias, 42, "sv-SE");

        var matcher = CreateMatcher();

        // Act
        var result = matcher.IsTagDetailsRequest(CreateRequest("/sv/tags/schema.org"));

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void IsTagDetailsRequest_StrictDomainMatchingWithoutDomain_ReturnsFalse() {
        // Arrange
        A.CallTo(() => _routingSettings.CurrentValue).Returns(new WebRoutingSettings { UseStrictDomainMatching = true });
        SetupPage("/tags", Core.Documents.TagsPage.ModelTypeAlias);

        var matcher = CreateMatcher();

        // Act
        var result = matcher.IsTagDetailsRequest(CreateRequest("/tags/schema.org"));

        // Assert
        result.ShouldBeFalse();
    }

    private TagsPageRequestMatcher CreateMatcher() =>
        new(_documentUrlService, _contentCache, _domainCache, _routingSettings);

    private void SetupPage(string route, string alias, int? domainId = null, string? culture = null) {
        var page = A.Fake<IPublishedContent>();
        var contentType = A.Fake<IPublishedContentType>();
        A.CallTo(() => contentType.Alias).Returns(alias);
        A.CallTo(() => page.ContentType).Returns(contentType);
        A.CallTo(() => _documentUrlService.GetDocumentKeyByRoute(route, culture, domainId, false)).Returns(_pageKey);
        A.CallTo(() => _contentCache.GetById(false, _pageKey)).Returns(page);
    }

    private static HttpRequest CreateRequest(string path) {
        var httpContext = new DefaultHttpContext();
        httpContext.Request.Scheme = "https";
        httpContext.Request.Host = new HostString("example.com");
        httpContext.Request.Path = path;
        return httpContext.Request;
    }
}
