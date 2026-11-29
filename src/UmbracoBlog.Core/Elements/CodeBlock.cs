using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Elements;

[UCFElementType("Code block", AllowInLibrary = false, Icon = UmbracoIcons.Code)]
[UCFFolderPath("Elements")]
public partial class CodeBlock {
    [UCFProperty("Language",
        UmbracoBlogCodingLanguageDataType.Alias)]
    public partial string Language { get; }

    [UCFProperty("Filename",
        UmbracoBlogTextDataType.Alias)]
    public partial string Filename { get; }

    [UCFProperty("Code",
        UmbracoBlogCodeEditorDataType.Alias,
        LabelOnTop = true)]
    public partial string Code { get; }
}
