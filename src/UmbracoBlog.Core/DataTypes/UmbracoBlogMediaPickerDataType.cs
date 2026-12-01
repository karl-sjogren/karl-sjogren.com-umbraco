using Shorthand.UmbracoCodeFirst.Attributes;
using Shorthand.UmbracoCodeFirst.Metadata;

namespace UmbracoBlog.Core.DataTypes;

[UCFDataType(
    "Media Picker",
    typeof(UmbracoEditors.MediaPickerSingle),
    typeof(UmbracoBlogMediaPickerDataType))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogMediaPickerDataType;

public sealed partial class UmbracoBlogMediaPickerDataType : UmbracoEditors.MediaPickerSingle.Configuration {
    public UmbracoBlogMediaPickerDataType() {
        AcceptedMediaTypeKeys = [UmbracoConstants.MediaTypes.Guids.ImageGuid];
        EnableLocalFocalPoint = false;
        Crops = [new CodeFirstMediaPickerCrop("thumbnail", 600, 400)];
    }
}
