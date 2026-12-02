using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.SearchPage;

namespace UmbracoBlog.Umbraco.Tests.Features.SearchPage;

public class SearchPageViewModelTests {
    [Fact]
    public void Constructor_Values_SetsProperties() {
        var content = new Core.Documents.SearchPage(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
        var hits = new List<SearchPageHitViewModel>();

        var viewModel = new SearchPageViewModel(content, "umbraco", hits) {
            PageNumber = 2,
            PageSize = 10,
            TotalHits = 25
        };

        viewModel.Content.ShouldBeSameAs(content);
        viewModel.SearchQuery.ShouldBe("umbraco");
        viewModel.SearchHits.ShouldBeSameAs(hits);
        viewModel.PageNumber.ShouldBe(2);
        viewModel.PageSize.ShouldBe(10);
        viewModel.TotalHits.ShouldBe(25);
    }
}
