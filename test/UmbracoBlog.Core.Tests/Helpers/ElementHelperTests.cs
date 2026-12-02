using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Helpers;

namespace UmbracoBlog.Core.Tests.Helpers;

public class ElementHelperTests {
    [Fact]
    public void GetViewComponentForElement_NullElement_ThrowsArgumentNullException() {
        var helper = CreateHelper();

        var action = () => helper.GetViewComponentForElement(null!);

        action.ShouldThrow<ArgumentNullException>();
    }

    [Fact]
    public void GetViewComponentForElement_MatchingAlias_ReturnsComponentNameCaseInsensitively() {
        var helper = CreateHelper("ContentBlock", "NoticeBlock");

        var result = helper.GetViewComponentForElement(CreateElement("noticeblock"));

        result.ShouldBe("NoticeBlock");
    }

    [Fact]
    public void GetViewComponentForElement_NoMatch_ThrowsInvalidOperationException() {
        var helper = CreateHelper("ContentBlock");

        var action = () => helper.GetViewComponentForElement(CreateElement("NoticeBlock"));

        action.ShouldThrow<InvalidOperationException>()
            .Message
            .ShouldBe("No view component found for element alias 'NoticeBlock'.");
    }

    [Fact]
    public void GetViewComponentForElement_MultipleMatches_ThrowsInvalidOperationException() {
        var helper = CreateHelper("NoticeBlock", "noticeblock");

        var action = () => helper.GetViewComponentForElement(CreateElement("NOTICEBLOCK"));

        action.ShouldThrow<InvalidOperationException>()
            .Message
            .ShouldBe("Multiple view components found for element alias 'NOTICEBLOCK'. View components: NoticeBlock, noticeblock");
    }

    [Fact]
    public async Task RenderViewComponentForElementAsync_WithoutContext_ThrowsArgumentNullExceptionAsync() {
        var helper = CreateHelper("ContentBlock");

        var action = () => helper.RenderViewComponentForElementAsync(CreateElement("ContentBlock"));

        await action.ShouldThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task RenderViewComponentForElementAsync_WithContext_InvokesComponentWithMergedArgumentsAsync() {
        var element = CreateElement("ContentBlock");
        var componentHelper = A.Fake<IViewComponentHelper>(options =>
            options.Implements<IViewContextAware>());
        var expectedContent = new HtmlString("<p>Rendered</p>");
        object? capturedArguments = null;
        A.CallTo(() => componentHelper.InvokeAsync("ContentBlock", A<object>._))
            .Invokes(call => capturedArguments = call.GetArgument<object>(1))
            .Returns(expectedContent);
        var viewContext = CreateViewContext(componentHelper);
        var helper = CreateHelper("ContentBlock");
        helper.Contextualize(viewContext);

        var result = await helper.RenderViewComponentForElementAsync(
            element,
            new { CssClass = "primary" });

        result.ShouldBeSameAs(expectedContent);
        var arguments = (IDictionary<string, object?>)capturedArguments!;
        arguments["element"].ShouldBeSameAs(element);
        arguments["CssClass"].ShouldBe("primary");
        A.CallTo(() => ((IViewContextAware)componentHelper).Contextualize(viewContext))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task RenderViewComponentForElementAsync_NoAdditionalArguments_InvokesWithElementAsync() {
        var element = CreateElement("ContentBlock");
        var componentHelper = A.Fake<IViewComponentHelper>(options =>
            options.Implements<IViewContextAware>());
        object? capturedArguments = null;
        A.CallTo(() => componentHelper.InvokeAsync("ContentBlock", A<object>._))
            .Invokes(call => capturedArguments = call.GetArgument<object>(1))
            .Returns(HtmlString.Empty);
        var helper = CreateHelper("ContentBlock");
        helper.Contextualize(CreateViewContext(componentHelper));

        await helper.RenderViewComponentForElementAsync(element);

        var properties = capturedArguments!.GetType().GetProperties();
        properties.ShouldHaveSingleItem();
        properties[0].Name.ShouldBe("element");
        properties[0].GetValue(capturedArguments).ShouldBeSameAs(element);
    }

    [Fact]
    public void MergeArguments_BothNull_ReturnsEmptyExpando() {
        var result = ElementHelper.MergeArguments(null, null);

        ((IDictionary<string, object?>)result).ShouldBeEmpty();
    }

    [Fact]
    public void MergeArguments_SecondObjectHasDuplicateProperty_UsesSecondValue() {
        var result = ElementHelper.MergeArguments(
            new { Name = "first", Value = 1 },
            new { Name = "second" });
        var arguments = (IDictionary<string, object?>)result;

        arguments["Name"].ShouldBe("second");
        arguments["Value"].ShouldBe(1);
    }

    private static ElementHelper CreateHelper(params string[] componentNames) {
        var provider = A.Fake<IViewComponentDescriptorCollectionProvider>();
        var descriptors = componentNames.Select(name => new ViewComponentDescriptor {
            ShortName = name
        });
        A.CallTo(() => provider.ViewComponents)
            .Returns(new ViewComponentDescriptorCollection(descriptors, 1));
        return new ElementHelper(provider, NullLogger<ElementHelper>.Instance);
    }

    private static IPublishedElement CreateElement(string alias) {
        var element = A.Fake<IPublishedElement>();
        var contentType = A.Fake<IPublishedContentType>();
        A.CallTo(() => contentType.Alias).Returns(alias);
        A.CallTo(() => element.ContentType).Returns(contentType);
        return element;
    }

    private static ViewContext CreateViewContext(IViewComponentHelper componentHelper) {
        var httpContext = new DefaultHttpContext {
            RequestServices = new ServiceCollection()
                .AddSingleton(componentHelper)
                .BuildServiceProvider()
        };
        return new ViewContext {
            HttpContext = httpContext
        };
    }
}
