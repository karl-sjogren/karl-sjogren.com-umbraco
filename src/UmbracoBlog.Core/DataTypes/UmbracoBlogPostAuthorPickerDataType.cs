using Shorthand.UmbracoCodeFirst.Attributes;
using UmbracoBlog.Core.Elements;

namespace UmbracoBlog.Core.DataTypes;

[UCFDataType(
    "Post Author Picker",
    typeof(UmbracoEditors.ElementPicker),
    typeof(UmbracoBlogPostAuthorPickerConfiguration))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogPostAuthorPickerDataType;

internal sealed class UmbracoBlogPostAuthorPickerConfiguration : UmbracoEditors.ElementPicker.Configuration {
    public UmbracoBlogPostAuthorPickerConfiguration() {
        MaxNumber = 1;
        Filter = [PostAuthorElement.ModelTypeAlias];
    }
}
