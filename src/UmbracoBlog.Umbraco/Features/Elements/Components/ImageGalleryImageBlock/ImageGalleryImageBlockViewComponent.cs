using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoBlog.Umbraco.Features.Elements.Components.ImageGalleryImageBlock;

public class ImageGalleryImageBlockViewComponent : ViewComponent {
    public Task<IViewComponentResult> InvokeAsync(IPublishedElement element) {
        return Task.FromResult(View(element as Core.Elements.ImageGalleryImageBlock) as IViewComponentResult);
    }
}
