using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models.Blocks;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Elements;

[UCFElementType("Image Gallery block", AllowInLibrary = true, Icon = UmbracoIcons.DocumentImage)]
[UCFFolderPath("Elements")]
public partial class ImageGalleryBlock {
    [UCFProperty(
        "Images",
        UmbracoBlogImageGalleryImagesDataType.Alias,
        SortOrder = 1)]
    [UCFDescription("The images for the gallery.")]
    public partial BlockListModel Images { get; }
}
