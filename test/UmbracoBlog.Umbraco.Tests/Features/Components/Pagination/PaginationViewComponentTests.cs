using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.Components.Pagination;

namespace UmbracoBlog.Umbraco.Tests.Features.Components.Pagination;

public class PaginationViewComponentTests {
    private readonly IFriendlyPublishedContentHelper _friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();

    [Fact]
    public void Invoke_MiddlePage_CreatesPreviousPagesNextAndCurrentMarkers() {
        // Arrange
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => _friendlyHelper.Url(content, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/blog/");

        var component = CreateComponent("?sort=newest");

        // Act
        var result = component.Invoke(2, 10, 25, content);

        // Assert
        var viewResult = result.ShouldBeOfType<ViewViewComponentResult>();
        var model = viewResult.ViewData!.Model.ShouldBeOfType<PaginationViewModel>();
        model.PageNumberLinks.Select(link => link.Label)
            .ShouldBe(["Previous", "1", "2", "3", "Next"]);
        model.PageNumberLinks.Select(link => link.Url)
            .ShouldBe([
                "https://example.com/blog/page-1/?sort=newest",
                "https://example.com/blog/page-1/?sort=newest",
                "https://example.com/blog/page-2/?sort=newest",
                "https://example.com/blog/page-3/?sort=newest",
                "https://example.com/blog/page-3/?sort=newest"
            ]);
        model.PageNumberLinks.Single(link => link.IsCurrent).Label.ShouldBe("2");
        model.PageNumberLinks.ElementAt(1).CssClass.ShouldBe("pagination-page");
        model.PageNumberLinks.ElementAt(2).CssClass.ShouldBe("pagination-page current");
    }

    [Theory]
    [InlineData(1, 2, "Next")]
    [InlineData(2, 2, "Previous")]
    public void Invoke_BoundaryPage_OnlyAddsValidDirectionalLink(int currentPage, int expectedLinks, string direction) {
        // Arrange
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => _friendlyHelper.Url(content, A<string?>._, A<UrlMode>._))
            .Returns("/");

        var component = CreateComponent();

        // Act
        var result = component.Invoke(currentPage, 10, 20, content);

        // Assert
        var viewResult = result.ShouldBeOfType<ViewViewComponentResult>();
        var model = viewResult.ViewData!.Model.ShouldBeOfType<PaginationViewModel>();
        model.PageNumberLinks.Count(link => link.Label == direction).ShouldBe(1);
        model.PageNumberLinks.Count.ShouldBe(expectedLinks + 1);
    }

    [Fact]
    public void Invoke_NoItems_ReturnsNoLinks() {
        // Arrange
        var content = A.Fake<IPublishedContent>();
        var component = CreateComponent();

        // Act
        var result = component.Invoke(1, 10, 0, content);

        // Assert
        var viewResult = result.ShouldBeOfType<ViewViewComponentResult>();
        viewResult.ViewData!.Model.ShouldBeOfType<PaginationViewModel>()
            .PageNumberLinks.ShouldBeEmpty();
    }

    private PaginationViewComponent CreateComponent(string queryString = "") {
        var component = new PaginationViewComponent(
            _friendlyHelper,
            NullLogger<PaginationViewComponent>.Instance);
        var httpContext = new DefaultHttpContext();
        httpContext.Request.QueryString = new QueryString(queryString);
        component.ViewComponentContext = new ViewComponentContext {
            ViewContext = new ViewContext { HttpContext = httpContext }
        };
        return component;
    }
}
