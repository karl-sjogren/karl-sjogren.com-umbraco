using Microsoft.AspNetCore.Http;
using Umbraco.Cms.Web.Common.Routing;
using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagsRoutableDocumentFilterTests {
    private readonly IRoutableDocumentFilter _inner = A.Fake<IRoutableDocumentFilter>();
    private readonly ITagsPageRequestMatcher _matcher = A.Fake<ITagsPageRequestMatcher>();
    private readonly DefaultHttpContext _httpContext = new();

    [Fact]
    public void IsDocumentRequest_InnerReturnsTrue_ReturnsTrueWithoutMatching() {
        // Arrange
        A.CallTo(() => _inner.IsDocumentRequest("/about")).Returns(true);

        var filter = CreateFilter();

        // Act
        var result = filter.IsDocumentRequest("/about");

        // Assert
        result.ShouldBeTrue();
        A.CallTo(() => _matcher.IsTagDetailsRequest(A<HttpRequest>._)).MustNotHaveHappened();
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void IsDocumentRequest_InnerReturnsFalse_ReturnsMatcherResult(bool isTagDetailsRequest) {
        // Arrange
        A.CallTo(() => _matcher.IsTagDetailsRequest(_httpContext.Request)).Returns(isTagDetailsRequest);

        var filter = CreateFilter();

        // Act
        var result = filter.IsDocumentRequest("/tags/schema.org");

        // Assert
        result.ShouldBe(isTagDetailsRequest);
    }

    [Fact]
    public void IsDocumentRequest_HttpContextUnavailable_ReturnsFalse() {
        // Arrange
        var filter = new TagsRoutableDocumentFilter(_inner, new HttpContextAccessor(), _matcher);

        // Act
        var result = filter.IsDocumentRequest("/tags/schema.org");

        // Assert
        result.ShouldBeFalse();
        A.CallTo(() => _matcher.IsTagDetailsRequest(A<HttpRequest>._)).MustNotHaveHappened();
    }

    private TagsRoutableDocumentFilter CreateFilter() =>
        new(_inner, new HttpContextAccessor { HttpContext = _httpContext }, _matcher);
}
