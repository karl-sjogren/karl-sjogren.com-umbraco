using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.StartPage;

namespace UmbracoBlog.Umbraco.Tests.Features.StartPage;

public class StartPageViewModelTests {
    [Fact]
    public void Constructor_Values_SetsContentPostsAndPagination() {
        // Arrange
        var content = new Core.Documents.StartPage(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
        var posts = new List<Core.Documents.BlogPost>();

        // Act
        var viewModel = new StartPageViewModel(content, posts) {
            PageNumber = 2,
            PageSize = 10,
            TotalPosts = 25
        };

        // Assert
        viewModel.Content.ShouldBeSameAs(content);
        viewModel.BlogPosts.ShouldBeSameAs(posts);
        viewModel.PageNumber.ShouldBe(2);
        viewModel.PageSize.ShouldBe(10);
        viewModel.TotalPosts.ShouldBe(25);
    }
}
