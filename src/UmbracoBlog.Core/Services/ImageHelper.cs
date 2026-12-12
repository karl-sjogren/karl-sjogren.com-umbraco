using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Core.Services;

public class ImageHelper : IImageHelper {
    private readonly IPublishedValueFallback _publishedValueFallback;

    public ImageHelper(IPublishedValueFallback publishedValueFallback) {
        _publishedValueFallback = publishedValueFallback;
    }

    public (int width, int height) GetImageDimensions(MediaWithCrops mediaItem) {
        var sourceWidth = mediaItem.Value<int?>(_publishedValueFallback, UmbracoConstants.Conventions.Media.Width);
        var sourceHeight = mediaItem.Value<int?>(_publishedValueFallback, UmbracoConstants.Conventions.Media.Height);
        return (sourceWidth ?? 0, sourceHeight ?? 0);
    }
}
