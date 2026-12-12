using Shorthand.UmbracoCodeFirst.Attributes;

namespace UmbracoBlog.Core.DataTypes;

[UCFDataType(
    "Document Picker",
    typeof(UmbracoEditors.DocumentPicker),
    typeof(UmbracoBlogContentPickerConfiguration))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogDocumentPickerDataType;

internal sealed class UmbracoBlogContentPickerConfiguration : UmbracoEditors.DocumentPicker.Configuration {
}
