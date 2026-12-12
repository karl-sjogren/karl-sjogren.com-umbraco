using Microsoft.AspNetCore.Mvc.ViewEngines;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Search;
using Umbraco.Cms.Core.Search.Querying;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.SearchPage;

namespace UmbracoBlog.Umbraco.Tests.Features.SearchPage;

public class SearchPageControllerTests {
    private readonly ISearcher _searcher = A.Fake<ISearcher>();
    private readonly IPublishedContentQuery _publishedContentQuery = A.Fake<IPublishedContentQuery>();
    private readonly IFriendlyPublishedContentHelper _friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task GetSearchResultsAsync_EmptyQuery_ReturnsEmptyWithoutSearchingAsync(string? query) {
        // Arrange
        var controller = CreateController();

        // Act
        var (results, total) = await controller.GetSearchResultsAsync(query!, 1, 10);

        // Assert
        results.ShouldBeEmpty();
        total.ShouldBe(0);
        A.CallTo(_searcher).MustNotHaveHappened();
    }

    [Fact]
    public async Task GetSearchResultsAsync_Hits_MapsKnownTypesAndIgnoresMissingContentAsync() {
        // Arrange
        var contentKey = Guid.NewGuid();
        var missingKey = Guid.NewGuid();

        var content = A.Fake<IPublishedContent>();
        var contentType = A.Fake<IPublishedContentType>();
        A.CallTo(() => content.Name).Returns("About");
        A.CallTo(() => contentType.Alias).Returns(Core.Documents.ContentPage.ModelTypeAlias);
        A.CallTo(() => content.ContentType).Returns(contentType);
        A.CallTo(() => content.Id).Returns(42);

        A.CallTo(() => _publishedContentQuery.Content(contentKey)).Returns(content);
        A.CallTo(() => _publishedContentQuery.Content(42)).Returns(content);
        A.CallTo(() => _publishedContentQuery.Content(missingKey)).Returns(null);
        A.CallTo(() => _friendlyHelper.Url(content, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/about");

        A.CallTo(_searcher)
            .WithReturnType<Task<SearchResult>>()
            .Returns(new SearchResult(
                2,
                [
                    new Document(contentKey, UmbracoObjectTypes.Document),
                    new Document(missingKey, UmbracoObjectTypes.Document)
                ],
                [],
                []));

        var controller = CreateController();

        // Act
        var (results, total) = await controller.GetSearchResultsAsync("about", 2, 10);

        // Assert
        results.ShouldHaveSingleItem().ShouldBe(new SearchPageHitViewModel(
            "About",
            "https://example.com/about",
            "Content"));
        total.ShouldBe(2);
        A.CallTo(_searcher)
            .WithReturnType<Task<SearchResult>>()
            .MustHaveHappenedOnceExactly();
    }

    private SearchPageController CreateController() => new(
        _searcher,
        _publishedContentQuery,
        _friendlyHelper,
        A.Fake<ILayoutViewModelFactory>(),
        A.Fake<ICompositeViewEngine>(),
        A.Fake<IUmbracoContextAccessor>(),
        NullLogger<SearchPageController>.Instance);
}
