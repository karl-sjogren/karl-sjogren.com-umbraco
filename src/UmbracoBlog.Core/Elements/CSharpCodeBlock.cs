using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Elements;

[UCFElementType("C# Code block", AllowInLibrary = false, Icon = UmbracoIcons.Code, Alias = "CSharpCodeBlock")]
[UCFFolderPath("Elements")]
public partial class CSharpCodeBlock {
    [UCFProperty("Code",
        UmbracoBlogCSharpCodeEditorDataType.Alias,
        LabelOnTop = true)]
    public partial string Code { get; }
}
