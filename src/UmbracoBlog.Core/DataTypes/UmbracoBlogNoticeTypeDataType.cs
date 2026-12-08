using Shorthand.UmbracoCodeFirst.Attributes;

namespace UmbracoBlog.Core.DataTypes;

[UCFDataType(
    "Notice type",
    typeof(UmbracoEditors.DropdownSingle),
    typeof(UmbracoBlogNoticeTypeConfiguration))]
[UCFFolderPath("CodeFirst")]
public partial class UmbracoBlogNoticeTypeDataType;

internal sealed class UmbracoBlogNoticeTypeConfiguration : UmbracoEditors.Dropdown.Configuration {
    public UmbracoBlogNoticeTypeConfiguration() {
        Items = [
            "info",
            "warning",
            "error",
            "success"
        ];
    }
}
