using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.BlogPost;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogPost;

public class BlogPostViewModelTests {
    [Fact]
    public void Constructor_Values_SetsProperties() {
        var content = new Core.Documents.BlogPost(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
        var posts = new List<BlogPostSimilarPostViewModel>();

        var viewModel = new BlogPostViewModel(content, posts);

        viewModel.Content.ShouldBeSameAs(content);
        viewModel.SimilarPosts.ShouldBeSameAs(posts);
    }
}
