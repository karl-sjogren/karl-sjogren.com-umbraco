using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.ViewModels;
using UmbracoBlog.Umbraco.Features.ErrorPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ErrorPage;

public class ErrorPageControllerTests {
    private const string _fallbackViewName = "~/Views/ErrorFallback.cshtml";

    private readonly ISiteSettingsHelper _siteSettingsHelper = A.Fake<ISiteSettingsHelper>();
    private readonly ILayoutViewModelFactory _layoutViewModelFactory = A.Fake<ILayoutViewModelFactory>();
    private readonly DefaultHttpContext _httpContext = new();

    public ErrorPageControllerTests() {
        // The exception handler middleware sets the status code before re-executing the request
        _httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
    }

    [Fact]
    public void Index_ErrorPageConfigured_ReturnsViewWithLayoutViewModel() {
        // Arrange
        var errorPage = CreateErrorPage();
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(CreateSiteSettings(errorPage));

        var expected = CreateLayoutViewModel(errorPage);
        A.CallTo(() => _layoutViewModelFactory.Create(errorPage, errorPage))
            .Returns(expected);

        var controller = CreateController();

        // Act
        var result = controller.Index();

        // Assert
        var viewResult = result.ShouldBeOfType<ViewResult>();
        viewResult.ViewName.ShouldBeNull();
        viewResult.Model.ShouldBeSameAs(expected);
        _httpContext.Response.StatusCode.ShouldBe(StatusCodes.Status500InternalServerError);
    }

    [Theory]
    [InlineData(StatusCodes.Status200OK)]
    [InlineData(StatusCodes.Status404NotFound)]
    public void Index_NotReachedThroughExceptionHandler_RedirectsToStartPage(int statusCode) {
        // Arrange
        _httpContext.Response.StatusCode = statusCode;
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(CreateSiteSettings(CreateErrorPage()));

        var controller = CreateController();

        // Act
        var result = controller.Index();

        // Assert
        var redirectResult = result.ShouldBeOfType<RedirectResult>();
        redirectResult.Url.ShouldBe("/");
        A.CallTo(_siteSettingsHelper).MustNotHaveHappened();
        A.CallTo(_layoutViewModelFactory).MustNotHaveHappened();
    }

    [Fact]
    public void Index_NoSiteSettings_ReturnsFallbackView() {
        // Arrange
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(null);

        var controller = CreateController();

        // Act
        var result = controller.Index();

        // Assert
        AssertFallbackView(result);
    }

    [Fact]
    public void Index_SiteSettingsWithoutErrorPage_ReturnsFallbackView() {
        // Arrange
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(CreateSiteSettings(null));

        var controller = CreateController();

        // Act
        var result = controller.Index();

        // Assert
        AssertFallbackView(result);
    }

    [Fact]
    public void Index_PickedPageIsNotErrorPage_ReturnsFallbackView() {
        // Arrange
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(CreateSiteSettings(A.Fake<IPublishedContent>()));

        var controller = CreateController();

        // Act
        var result = controller.Index();

        // Assert
        AssertFallbackView(result);
    }

    private void AssertFallbackView(IActionResult result) {
        var viewResult = result.ShouldBeOfType<ViewResult>();
        viewResult.ViewName.ShouldBe(_fallbackViewName);
        viewResult.Model.ShouldBeNull();
        _httpContext.Response.StatusCode.ShouldBe(StatusCodes.Status500InternalServerError);
        A.CallTo(_layoutViewModelFactory).MustNotHaveHappened();
    }

    private ErrorPageController CreateController() =>
        new(
            _siteSettingsHelper,
            _layoutViewModelFactory,
            NullLogger<ErrorPageController>.Instance) {
            ControllerContext = new ControllerContext { HttpContext = _httpContext }
        };

    private static Core.Elements.SiteSettingsElement CreateSiteSettings(IPublishedContent? errorPage) {
        var element = A.Fake<IPublishedElement>();
        if(errorPage is not null) {
            SetupProperty(element, Core.Elements.SiteSettingsElement.PropertyAliases.ErrorPage, errorPage);
        }

        return new Core.Elements.SiteSettingsElement(element, A.Fake<IPublishedValueFallback>());
    }

    private static Core.Documents.ErrorPage CreateErrorPage() =>
        new(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());

    private static LayoutViewModel<Core.Documents.ErrorPage> CreateLayoutViewModel(Core.Documents.ErrorPage errorPage) =>
        new(errorPage) {
            MetaTitle = "Error",
            Url = "/error",
            CanonicalUrl = "https://example.com/error",
            SiteSettings = null,
            CopyrightYear = 2026,
            Content = errorPage
        };

    private static void SetupProperty(IPublishedElement element, string alias, object value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => element.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }
}
