using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Routing;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.ViewModels;
using UmbracoBlog.Umbraco.Features.NotFoundPage;

namespace UmbracoBlog.Umbraco.Tests.Features.NotFoundPage;

public class NotFoundPageControllerTests {
    private readonly ILayoutViewModelFactory _layoutViewModelFactory = A.Fake<ILayoutViewModelFactory>();
    private readonly DefaultHttpContext _httpContext = new();

    [Fact]
    public void Index_NotFoundPage_ReturnsViewWithLayoutViewModel() {
        // Arrange
        var notFoundPage = CreateNotFoundPage();

        var expected = new LayoutViewModel<Core.Documents.NotFoundPage>(notFoundPage) {
            MetaTitle = "Not found",
            Url = "/not-found",
            CanonicalUrl = "https://example.com/not-found",
            SiteSettings = null,
            CopyrightYear = 2026,
            Content = notFoundPage
        };
        A.CallTo(() => _layoutViewModelFactory.Create(notFoundPage, notFoundPage))
            .Returns(expected);

        var controller = CreateController(notFoundPage);

        // Act
        var result = controller.Index();

        // Assert
        var viewResult = result.ShouldBeOfType<ViewResult>();
        viewResult.Model.ShouldBeSameAs(expected);
    }

    [Fact]
    public void Index_NotFoundPage_SetsNotFoundStatusCode() {
        // Arrange
        var controller = CreateController(CreateNotFoundPage());

        // Act
        controller.Index();

        // Assert
        _httpContext.Response.StatusCode.ShouldBe(StatusCodes.Status404NotFound);
    }

    [Fact]
    public void Index_CurrentPageIsNotNotFoundPage_ReturnsNotFound() {
        // Arrange
        var controller = CreateController(A.Fake<IPublishedContent>());

        // Act
        var result = controller.Index();

        // Assert
        result.ShouldBeOfType<NotFoundResult>();
        A.CallTo(_layoutViewModelFactory).MustNotHaveHappened();
    }

    private NotFoundPageController CreateController(IPublishedContent currentPage) {
        var publishedRequest = A.Fake<IPublishedRequest>();
        A.CallTo(() => publishedRequest.PublishedContent).Returns(currentPage);
        _httpContext.Features.Set(new UmbracoRouteValues(publishedRequest, new ControllerActionDescriptor()));

        return new NotFoundPageController(
            _layoutViewModelFactory,
            A.Fake<ICompositeViewEngine>(),
            A.Fake<IUmbracoContextAccessor>(),
            NullLogger<NotFoundPageController>.Instance) {
            ControllerContext = new ControllerContext { HttpContext = _httpContext }
        };
    }

    private static Core.Documents.NotFoundPage CreateNotFoundPage() =>
        new(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
}
