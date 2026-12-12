using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Search.Querying;
using UmbracoBlog.Umbraco.Features.BlogPost;
using UmbracoBlog.Umbraco.Features.Search;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogPost;

public class BlogPostSimilarPostsServiceTests {
    private readonly IUmbracoBlogSearcher _searcher = A.Fake<IUmbracoBlogSearcher>();
    private readonly IPublishedContentQuery _publishedContentQuery = A.Fake<IPublishedContentQuery>();

    [Fact]
    public void GetSimilarPosts_NoTags_ReturnsEmptyWithoutSearching() {
        // Arrange
        var post = CreateBlogPost(Guid.NewGuid(), []);

        var service = CreateService();

        // Act
        var posts = service.GetSimilarPosts(post, 6, 1);

        // Assert
        posts.ShouldBeEmpty();
        A.CallTo(_searcher).MustNotHaveHappened();
    }

    [Fact]
    public void GetSimilarPosts_SearchResults_MapsOnlyPublishedBlogPosts() {
        // Arrange
        var currentPost = CreateBlogPost(Guid.NewGuid(), ["Umbraco", "CSharp"]);
        var firstKey = Guid.NewGuid();
        var secondKey = Guid.NewGuid();
        var firstPost = CreateBlogPost(firstKey, []);
        var secondContent = A.Fake<IPublishedContent>();

        A.CallTo(() => _publishedContentQuery.Content(firstKey)).Returns(firstPost);
        A.CallTo(() => _publishedContentQuery.Content(secondKey)).Returns(secondContent);
        A.CallTo(_searcher)
            .WithReturnType<SearchResult>()
            .Returns(new SearchResult(
                2,
                [
                    new Document(firstKey, global::Umbraco.Cms.Core.Models.UmbracoObjectTypes.Document),
                    new Document(secondKey, global::Umbraco.Cms.Core.Models.UmbracoObjectTypes.Document)
                ],
                [],
                []));

        var service = CreateService();

        // Act
        var posts = service.GetSimilarPosts(currentPost, 6, 1);

        // Assert
        posts.ShouldHaveSingleItem().ShouldBeSameAs(firstPost);

        A.CallTo(_searcher)
            .WithReturnType<SearchResult>()
            .MustHaveHappenedOnceExactly();
    }

    private BlogPostSimilarPostsService CreateService() => new(
        _searcher,
        _publishedContentQuery,
        NullLogger<BlogPostSimilarPostsService>.Instance);

    private static Core.Documents.BlogPost CreateBlogPost(Guid key, string[] tags) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Key).Returns(key);
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.BlogPost.PropertyAliases.Tags))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(tags);
        return new Core.Documents.BlogPost(content, A.Fake<IPublishedValueFallback>());
    }
}
