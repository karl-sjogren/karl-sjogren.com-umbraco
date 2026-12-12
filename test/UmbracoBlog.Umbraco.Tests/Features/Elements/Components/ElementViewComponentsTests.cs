using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.Features.Elements.Components.CodeBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ContentBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ImageBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ImageGalleryBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.ImageGalleryImageBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.MermaidBlock;
using UmbracoBlog.Umbraco.Features.Elements.Components.NoticeBlock;

namespace UmbracoBlog.Umbraco.Tests.Features.Elements.Components;

public class ElementViewComponentsTests {
    public static TheoryData<Type, Type, string?> ViewComponents => new() {
        { typeof(CodeBlockViewComponent), typeof(Core.Elements.CodeBlock), "Default" },
        { typeof(ContentBlockViewComponent), typeof(Core.Elements.ContentBlock), "Default" },
        { typeof(ImageBlockViewComponent), typeof(Core.Elements.ImageBlock), "Default" },
        { typeof(ImageGalleryBlockViewComponent), typeof(Core.Elements.ImageGalleryBlock), "Default" },
        { typeof(ImageGalleryImageBlockViewComponent), typeof(Core.Elements.ImageGalleryImageBlock), null },
        { typeof(MermaidBlockViewComponent), typeof(Core.Elements.MermaidBlock), "Default" },
        { typeof(NoticeBlockViewComponent), typeof(Core.Elements.NoticeBlock), "Default" }
    };

    [Theory]
    [MemberData(nameof(ViewComponents))]
    public async Task InvokeAsync_Element_RendersExpectedViewAndModelAsync(
        Type componentType,
        Type elementType,
        string? expectedViewName) {
        // Arrange
        var component = (ViewComponent)Activator.CreateInstance(componentType)!;
        var element = (IPublishedElement)Activator.CreateInstance(
            elementType,
            A.Fake<IPublishedElement>(),
            A.Fake<IPublishedValueFallback>())!;
        var method = componentType.GetMethod(nameof(CodeBlockViewComponent.InvokeAsync))!;

        // Act
        var result = await ((Task<IViewComponentResult>)method.Invoke(component, [element])!);

        // Assert
        var viewResult = result.ShouldBeOfType<ViewViewComponentResult>();
        viewResult.ViewName.ShouldBe(expectedViewName);
        viewResult.ViewData!.Model.ShouldBeSameAs(element);
    }
}
