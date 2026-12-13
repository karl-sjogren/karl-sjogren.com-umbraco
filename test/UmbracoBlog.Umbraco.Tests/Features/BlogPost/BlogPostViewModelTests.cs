using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.BlogPost;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogPost;

public class BlogPostViewModelTests {
    [Fact]
    public void Constructor_Values_SetsProperties() {
        // Arrange
        var content = new Core.Documents.BlogPost(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
        var posts = new List<BlogPostSimilarPostViewModel>();

        // Act
        var viewModel = new BlogPostViewModel(content, posts, TimeSpan.FromMinutes(5));

        // Assert
        viewModel.Content.ShouldBeSameAs(content);
        viewModel.SimilarPosts.ShouldBeSameAs(posts);
        viewModel.ReadingTime.ShouldBe(TimeSpan.FromMinutes(5));
    }
}
