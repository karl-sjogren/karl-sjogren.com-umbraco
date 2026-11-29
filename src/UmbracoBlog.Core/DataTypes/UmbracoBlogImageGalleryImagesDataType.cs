using Shorthand.UmbracoCodeFirst.Attributes;
using UmbracoBlog.Core.Elements;

namespace UmbracoBlog.Core.DataTypes;

[UCFDataType(
    "Image Gallery Images",
    typeof(UmbracoEditors.BlockList),
    typeof(UmbracoBlogImageGalleryImagesConfiguration))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogImageGalleryImagesDataType;

internal sealed class UmbracoBlogImageGalleryImagesConfiguration : UmbracoEditors.BlockList.Configuration {
    public UmbracoBlogImageGalleryImagesConfiguration() {
        BlockTypes = [
            new(ImageGalleryImageBlock.ModelTypeAlias) {
                Label = $"Image block: {{umbContentName: {ImageGalleryImageBlock.PropertyAliases.Image} | truncate: 64}}",
                BackgroundColor = "#9827b4",
                IconColor = "#ffffff"
            },
        ];
        UseInlineEditingAsDefault = true;
        CreateModalSize = "medium";
    }
}
