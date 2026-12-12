using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagsPageViewModelTests {
    [Fact]
    public void Constructor_ContentAndTags_SetsProperties() {
        // Arrange
        var content = A.Fake<Core.Documents.TagsPage>();
        var tags = new List<TagsPageHitViewModel> {
            new("Umbraco", 3)
        };

        // Act
        var viewModel = new TagsPageViewModel(content, tags);

        // Assert
        viewModel.Content.ShouldBeSameAs(content);
        viewModel.Tags.ShouldBeSameAs(tags);
    }
}
