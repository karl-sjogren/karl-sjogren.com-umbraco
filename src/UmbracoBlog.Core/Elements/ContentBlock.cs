using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Strings;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Elements;

[UCFElementType("Content block", AllowInLibrary = true, Icon = UmbracoIcons.Document)]
[UCFFolderPath("Elements")]
public partial class ContentBlock {
    [UCFProperty("Content",
        UmbracoBlogRichTextDataType.Alias,
        LabelOnTop = true)]
    public partial IHtmlEncodedString Content { get; }
}
