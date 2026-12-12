using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.SearchPage;

namespace UmbracoBlog.Umbraco.Tests.Features.SearchPage;

public class SearchPageViewModelTests {
    [Fact]
    public void Constructor_Values_SetsProperties() {
        // Arrange
        var content = new Core.Documents.SearchPage(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
        var hits = new List<SearchPageHitViewModel>();

        // Act
        var viewModel = new SearchPageViewModel(content, "umbraco", hits) {
            PageNumber = 2,
            PageSize = 10,
            TotalHits = 25
        };

        // Assert
        viewModel.Content.ShouldBeSameAs(content);
        viewModel.SearchQuery.ShouldBe("umbraco");
        viewModel.SearchHits.ShouldBeSameAs(hits);
        viewModel.PageNumber.ShouldBe(2);
        viewModel.PageSize.ShouldBe(10);
        viewModel.TotalHits.ShouldBe(25);
    }
}
