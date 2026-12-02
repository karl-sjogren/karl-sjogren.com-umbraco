using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagDetailsViewModelTests {
    [Fact]
    public void Constructor_Values_SetsProperties() {
        var content = A.Fake<Core.Documents.TagsPage>();
        var posts = new List<TagsDetailsBlogPostViewModel> {
            new("Test post", new DateTime(2026, 12, 2), "https://example.com/test-post")
        };

        var viewModel = new TagDetailsViewModel(content, "umbraco", posts);

        viewModel.Content.ShouldBeSameAs(content);
        viewModel.Tag.ShouldBe("umbraco");
        viewModel.BlogPosts.ShouldBeSameAs(posts);
    }
}
