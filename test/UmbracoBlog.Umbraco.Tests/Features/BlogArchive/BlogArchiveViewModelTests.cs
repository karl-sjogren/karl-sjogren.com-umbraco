using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.BlogArchive;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogArchive;

public class BlogArchiveViewModelTests {
    [Fact]
    public void Constructor_Values_SetsProperties() {
        // Arrange
        var content = new Core.Documents.BlogArchive(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
        var posts = new List<BlogArchiveYearViewModel> {
            new(2026, [])
        };

        // Act
        var viewModel = new BlogArchiveViewModel(content, posts);

        // Assert
        viewModel.Content.ShouldBeSameAs(content);
        viewModel.BlogPosts.ShouldBeSameAs(posts);
        viewModel.BlogPosts.Single().Year.ShouldBe(2026);
    }
}
