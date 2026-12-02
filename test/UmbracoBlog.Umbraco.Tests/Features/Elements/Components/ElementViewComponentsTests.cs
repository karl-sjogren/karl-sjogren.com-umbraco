using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.Elements.Components.CodeBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ContentBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.CSharpCodeBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ImageBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ImageGalleryBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ImageGalleryImageBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.JavascriptCodeBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.MermaidBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.NoticeBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ShellCodeBlock;

namespace UmbracoBlog.Umbraco.Tests.Features.Elements.Components;

public class ElementViewComponentsTests {
    public static TheoryData<Type, Type, string?> ViewComponents => new() {
        { typeof(CodeBlockViewComponent), typeof(Core.Elements.CodeBlock), "Default" },
        { typeof(ContentBlockViewComponent), typeof(Core.Elements.ContentBlock), "Default" },
        { typeof(CSharpCodeBlockViewComponent), typeof(Core.Elements.CSharpCodeBlock), "Default" },
        { typeof(ImageBlockViewComponent), typeof(Core.Elements.ImageBlock), "Default" },
        { typeof(ImageGalleryBlockViewComponent), typeof(Core.Elements.ImageGalleryBlock), "Default" },
        { typeof(ImageGalleryImageBlockViewComponent), typeof(Core.Elements.ImageGalleryImageBlock), null },
        { typeof(JavascriptCodeBlockViewComponent), typeof(Core.Elements.JavascriptCodeBlock), "Default" },
        { typeof(MermaidBlockViewComponent), typeof(Core.Elements.MermaidBlock), "Default" },
        { typeof(NoticeBlockViewComponent), typeof(Core.Elements.NoticeBlock), "Default" },
        { typeof(ShellCodeBlockViewComponent), typeof(Core.Elements.ShellCodeBlock), "Default" }
    };

    [Theory]
    [MemberData(nameof(ViewComponents))]
    public async Task InvokeAsync_Element_RendersExpectedViewAndModelAsync(
        Type componentType,
        Type elementType,
        string? expectedViewName) {
        var component = (ViewComponent)Activator.CreateInstance(componentType)!;
        var element = (IPublishedElement)Activator.CreateInstance(
            elementType,
            A.Fake<IPublishedElement>(),
            A.Fake<IPublishedValueFallback>())!;
        var method = componentType.GetMethod(nameof(CodeBlockViewComponent.InvokeAsync))!;

        var result = await ((Task<IViewComponentResult>)method.Invoke(component, [element])!);

        var viewResult = result.ShouldBeOfType<ViewViewComponentResult>();
        viewResult.ViewName.ShouldBe(expectedViewName);
        viewResult.ViewData!.Model.ShouldBeSameAs(element);
    }
}
