using Microsoft.AspNetCore.Mvc.ViewComponents;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Documents.Composites;
using UmbracoBlog.Umbraco.Features.Components.Navigation;

namespace UmbracoBlog.Umbraco.Tests.Features.Components.Navigation;

public class NavigationViewComponentTests {
    private readonly IFriendlyPublishedContentHelper _friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();
    private readonly IPublishedContentQuery _publishedContentQuery = A.Fake<IPublishedContentQuery>();

    [Fact]
    public void Invoke_NoStartPage_ReturnsEmptyNavigation() {
        // Arrange
        var component = CreateComponent();

        // Act
        var result = component.Invoke();

        // Assert
        var viewResult = result.ShouldBeOfType<ViewViewComponentResult>();
        var model = viewResult.ViewData!.Model.ShouldBeOfType<NavigationViewModel>();
        model.Items.ShouldBeEmpty();
    }

    [Fact]
    public void Invoke_StartPageAndVisibleChildren_ReturnsHomeThenVisibleChildren() {
        // Arrange
        var startPage = CreateStartPage();
        var visible = CreateNavigationContent("Visible", true);
        var hidden = CreateNavigationContent("Hidden", false);

        A.CallTo(() => _publishedContentQuery.ContentAtRoot()).Returns([startPage]);
        A.CallTo(_friendlyHelper)
            .WithReturnType<IEnumerable<IPublishedContent>>()
            .Returns([visible, hidden]);
        A.CallTo(() => _friendlyHelper.Url(A<IPublishedContent>._!, A<string?>._, A<UrlMode>._))
            .ReturnsLazily(call => $"https://example.com/{call.GetArgument<IPublishedContent>(0)!.Name}");

        var component = CreateComponent();

        // Act
        var result = component.Invoke();

        // Assert
        var viewResult = result.ShouldBeOfType<ViewViewComponentResult>();
        var model = viewResult.ViewData!.Model.ShouldBeOfType<NavigationViewModel>();
        model.Items.Select(item => item.Title).ShouldBe(["Home", "Visible"]);
    }

    [Theory]
    [InlineData(null, "fas fa-circle")]
    [InlineData("", "fas fa-circle")]
    [InlineData("invalid", "fas fa-circle")]
    [InlineData("fas|code", "fas fa-code")]
    [InlineData("fab|github", "fab fa-github")]
    public void ParseIcon_Value_ReturnsExpectedCssClass(string? value, string expected) {
        // Act
        var result = NavigationItem.ParseIcon(value);

        // Assert
        result.ShouldBe(expected);
    }

    [Fact]
    public void Constructor_NavigationNameMissing_UsesContentNameAndOmitsEmptyIcon() {
        // Arrange
        var content = CreateNavigationContent(null, true, name: "About", icon: null);

        A.CallTo(() => _friendlyHelper.Url(content, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/about");

        // Act
        var item = new NavigationItem(content, _friendlyHelper);

        // Assert
        item.Title.ShouldBe("About");
        item.Url.ShouldBe("https://example.com/about");
        item.Icon.ShouldBeNull();
    }

    private NavigationViewComponent CreateComponent() => new(
        _friendlyHelper,
        _publishedContentQuery,
        NullLogger<NavigationViewComponent>.Instance);

    private static Core.Documents.StartPage CreateStartPage() {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns("Home");
        SetProperty(content, "navigationName", "Home");
        return new Core.Documents.StartPage(content, A.Fake<IPublishedValueFallback>());
    }

    private static INavigationComposite CreateNavigationContent(
        string? navigationName,
        bool showInNavigation,
        string? name = null,
        string? icon = "fas|code") {
        var content = A.Fake<INavigationComposite>();
        A.CallTo(() => content.NavigationName).Returns(navigationName!);
        A.CallTo(() => content.ShowInNavigation).Returns(showInNavigation);
        A.CallTo(() => content.NavigationIcon).Returns(icon!);
        A.CallTo(() => content.Name).Returns(name ?? navigationName!);
        return content;
    }

    private static void SetProperty<T>(IPublishedContent content, string alias, T value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }
}
