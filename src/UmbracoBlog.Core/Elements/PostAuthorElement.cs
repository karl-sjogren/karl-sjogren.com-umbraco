using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Strings;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Elements;

[UCFElementType("Post Author", AllowInLibrary = true, Icon = UmbracoIcons.UserGlasses)]
[UCFFolderPath("Elements")]
public partial class PostAuthorElement {
    [UCFProperty("First Name",
        UmbracoBlogTextDataType.Alias)]
    public partial string FirstName { get; }

    [UCFProperty("Last Name",
        UmbracoBlogTextDataType.Alias)]
    public partial string LastName { get; }

    [UCFProperty("Email",
        UmbracoBlogTextDataType.Alias)]
    public partial string Email { get; }

    [UCFProperty("Website",
        UmbracoBlogTextDataType.Alias)]
    public partial string Website { get; }

    [UCFProperty("Bio",
        UmbracoBlogRichTextDataType.Alias)]
    public partial IHtmlEncodedString Bio { get; }

    [UCFProperty("Picture",
        DataTypeKey = UmbracoConstants.DataTypes.Guids.MediaPicker3SingleImage)]
    public partial MediaWithCrops? Picture { get; }

    public string FullName => $"{FirstName} {LastName}";
}
