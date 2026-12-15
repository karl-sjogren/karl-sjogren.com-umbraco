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
using UmbracoBlog.Umbraco.Features.ContentPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ContentPage;

public class ContentPageControllerTests {
    private readonly ILayoutViewModelFactory _layoutViewModelFactory = A.Fake<ILayoutViewModelFactory>();

    [Fact]
    public void Index_ContentPage_UsesPageAsContentAndViewModel() {
        // Arrange
        var contentPage = new Core.Documents.ContentPage(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());

        var expected = new LayoutViewModel<Core.Documents.ContentPage>(contentPage) {
            MetaTitle = "Content",
            Url = "/content",
            CanonicalUrl = "https://example.com/content",
            SiteSettings = null,
            CopyrightYear = 2026,
            Content = contentPage
        };
        A.CallTo(() => _layoutViewModelFactory.Create(contentPage, contentPage))
            .Returns(expected);

        var controller = CreateController(contentPage);

        // Act
        var result = controller.Index();

        // Assert
        var viewResult = result.ShouldBeOfType<ViewResult>();
        viewResult.Model.ShouldBeSameAs(expected);
    }

    [Fact]
    public void Index_CurrentPageIsNotContentPage_ReturnsNotFound() {
        // Arrange
        var controller = CreateController(A.Fake<IPublishedContent>());

        // Act
        var result = controller.Index();

        // Assert
        result.ShouldBeOfType<NotFoundResult>();
        A.CallTo(_layoutViewModelFactory).MustNotHaveHappened();
    }

    private ContentPageController CreateController(IPublishedContent currentPage) {
        var publishedRequest = A.Fake<IPublishedRequest>();
        A.CallTo(() => publishedRequest.PublishedContent).Returns(currentPage);

        var httpContext = new DefaultHttpContext();
        httpContext.Features.Set(new UmbracoRouteValues(publishedRequest, new ControllerActionDescriptor()));

        return new ContentPageController(
            _layoutViewModelFactory,
            A.Fake<ICompositeViewEngine>(),
            A.Fake<IUmbracoContextAccessor>(),
            NullLogger<ContentPageController>.Instance) {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };
    }
}
