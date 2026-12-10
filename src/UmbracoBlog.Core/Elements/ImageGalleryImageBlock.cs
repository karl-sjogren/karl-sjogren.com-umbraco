using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Elements;

[UCFElementType("Image Gallery Image block", AllowInLibrary = false, Icon = UmbracoIcons.DocumentImage)]
[UCFFolderPath("Elements")]
public partial class ImageGalleryImageBlock {
    [UCFProperty("Image", DataTypeKey = UmbracoConstants.DataTypes.Guids.MediaPicker3SingleImage)]
#pragma warning disable UCF109
    public partial MediaWithCrops? Image { get; }
#pragma warning restore UCF109

    [UCFProperty("Description",
        UmbracoBlogTextDataType.Alias)]
    public partial string Description { get; }
}
