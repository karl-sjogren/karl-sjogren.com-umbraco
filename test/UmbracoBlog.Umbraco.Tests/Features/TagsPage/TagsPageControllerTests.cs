using Microsoft.AspNetCore.Mvc.ViewEngines;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Search;
using Umbraco.Cms.Core.Search.Querying;
using Umbraco.Cms.Core.Search.Querying.Faceting;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagsPageControllerTests {
    private readonly ISearcher _searcher = A.Fake<ISearcher>();
    private readonly IPublishedContentQuery _publishedContentQuery = A.Fake<IPublishedContentQuery>();
    private readonly IFriendlyPublishedContentHelper _friendlyPublishedContentHelper = A.Fake<IFriendlyPublishedContentHelper>();

    [Fact]
    public async Task GetTagsAsync_FacetValues_ReturnsTagsOrderedByCountAsync() {
        // Arrange
        SetSearchResult(new SearchResult(
            3,
            [],
            [
                new FacetResult(Core.Documents.BlogPost.PropertyAliases.Tags, [
                    new KeywordFacetValue("Umbraco", 2),
                    new KeywordFacetValue("CSharp", 5),
                    new KeywordFacetValue("DotNet", 3)
                ])
            ],
            []));

        var controller = CreateController();

        // Act
        var tags = await controller.GetTagsAsync(TestCancellationToken);

        // Assert
        tags.ShouldBe([
            new TagsPageHitViewModel("CSharp", 5),
            new TagsPageHitViewModel("DotNet", 3),
            new TagsPageHitViewModel("Umbraco", 2)
        ]);
    }

    [Fact]
    public async Task GetTagsAsync_TagsFacetMissing_ReturnsEmptyCollectionAsync() {
        // Arrange
        SetSearchResult(new SearchResult(0, [], [], []));

        var controller = CreateController();

        // Act
        var tags = await controller.GetTagsAsync(TestCancellationToken);

        // Assert
        tags.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetBlogPostsByTagAsync_SearchHits_MapsPublishedBlogPostsAsync() {
        // Arrange
        var firstKey = Guid.NewGuid();
        var secondKey = Guid.NewGuid();
        var firstContent = A.Fake<IPublishedContent>();
        var secondContent = A.Fake<IPublishedContent>();
        A.CallTo(() => firstContent.Name).Returns("First post");
        A.CallTo(() => secondContent.Name).Returns("Second post");

        var firstPost = CreateBlogPost(firstContent, new DateTime(2026, 12, 2));
        var secondPost = CreateBlogPost(secondContent, new DateTime(2026, 12, 1));
        A.CallTo(() => _publishedContentQuery.Content(firstKey)).Returns(firstPost);
        A.CallTo(() => _publishedContentQuery.Content(secondKey)).Returns(secondPost);

        A.CallTo(() => _friendlyPublishedContentHelper.Url(firstPost, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/first");
        A.CallTo(() => _friendlyPublishedContentHelper.Url(secondPost, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/second");

        SetSearchResult(new SearchResult(
            2,
            [
                new Document(firstKey, UmbracoObjectTypes.Document),
                new Document(secondKey, UmbracoObjectTypes.Document)
            ],
            [],
            []));

        var controller = CreateController();

        // Act
        var posts = await controller.GetBlogPostsByTagAsync("umbraco");

        // Assert
        posts.ShouldBe([
            new TagsDetailsBlogPostViewModel("First post", new DateTime(2026, 12, 2), "https://example.com/first"),
            new TagsDetailsBlogPostViewModel("Second post", new DateTime(2026, 12, 1), "https://example.com/second")
        ]);
    }

    [Fact]
    public async Task GetBlogPostsByTagAsync_NonBlogPostHits_IgnoresHitsAsync() {
        // Arrange
        var key = Guid.NewGuid();
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => _publishedContentQuery.Content(key)).Returns(content);

        SetSearchResult(new SearchResult(
            1,
            [new Document(key, UmbracoObjectTypes.Document)],
            [],
            []));

        var controller = CreateController();

        // Act
        var posts = await controller.GetBlogPostsByTagAsync("umbraco");

        // Assert
        posts.ShouldBeEmpty();
    }

    private TagsPageController CreateController() => new(
        _searcher,
        _publishedContentQuery,
        _friendlyPublishedContentHelper,
        A.Fake<ILayoutViewModelFactory>(),
        A.Fake<ICompositeViewEngine>(),
        A.Fake<IUmbracoContextAccessor>(),
        NullLogger<TagsPageController>.Instance);

    private void SetSearchResult(SearchResult result) =>
        A.CallTo(_searcher)
            .WithReturnType<Task<SearchResult>>()
            .Returns(result);

    private static Core.Documents.BlogPost CreateBlogPost(IPublishedContent content, DateTime publishDate) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.BlogPost.PropertyAliases.PublishDate))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(publishDate);
        return new Core.Documents.BlogPost(content, A.Fake<IPublishedValueFallback>());
    }
}
