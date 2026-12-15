using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Elements;

[UCFElementType("Site settings", AllowInLibrary = true, Icon = UmbracoIcons.Settings)]
[UCFFolderPath("Elements")]
public partial class SiteSettingsElement {
    [UCFProperty("Site name",
        UmbracoBlogTextDataType.Alias,
        Mandatory = true)]
    public partial string SiteName { get; }

    [UCFProperty("Site owner",
        UmbracoBlogTextDataType.Alias,
        Mandatory = true)]
    public partial string SiteOwner { get; }

    [UCFProperty("Site tagline",
        UmbracoBlogTextDataType.Alias)]
    public partial string SiteTagline { get; }

    [UCFProperty("Github link",
        UmbracoBlogTextDataType.Alias)]
    public partial string GithubLink { get; }

    [UCFProperty("Stackoverflow link",
        UmbracoBlogTextDataType.Alias)]
    public partial string StackoverflowLink { get; }

    [UCFProperty("Email",
        UmbracoBlogEmailDataType.Alias)]
    public partial string Email { get; }

    [UCFProperty(
        "Default SEO Image",
        DataTypeKey = UmbracoConstants.DataTypes.Guids.MediaPicker3SingleImage)]
    [UCFDescription("The default SEO image for the site. Used if the page does not have a specific SEO image.")]
    public partial MediaWithCrops? DefaultSeoImage { get; }

    [UCFProperty("Not found page",
        UmbracoBlogDocumentPickerDataType.Alias)]
    public partial IPublishedContent NotFoundPage { get; }

    [UCFProperty("Error page",
        UmbracoBlogDocumentPickerDataType.Alias)]
    public partial IPublishedContent ErrorPage { get; }
}
