using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagsPageViewModelTests {
    [Fact]
    public void Constructor_ContentAndTags_SetsProperties() {
        var content = A.Fake<Core.Documents.TagsPage>();
        var tags = new List<TagsPageHitViewModel> {
            new("Umbraco", 3)
        };

        var viewModel = new TagsPageViewModel(content, tags);

        viewModel.Content.ShouldBeSameAs(content);
        viewModel.Tags.ShouldBeSameAs(tags);
    }
}
