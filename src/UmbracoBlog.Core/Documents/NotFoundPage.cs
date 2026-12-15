using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Strings;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Documents;

[UCFDocument(
    "Not Found Page",
    Icon = UmbracoIcons.Binoculars,
    AllowAsRoot = false,
    DefaultTemplateAlias = UmbracoTemplates.NotFoundPage.Index,
    AllowedTemplateAliases = new[] { UmbracoTemplates.NotFoundPage.Index })]
[UCFComposite(typeof(Composites.SeoComposite))]
public partial class NotFoundPage {
    [UCFProperty(
        "Main heading",
        UmbracoBlogTextDataType.Alias,
        SortOrder = 1,
        Mandatory = true)]
    [UCFDescription("The main heading for the not found page.")]
    [ContentTab]
    public partial string MainHeading { get; }

    [UCFProperty("Content",
        UmbracoBlogRichTextDataType.Alias,
        LabelOnTop = true, SortOrder = 2)]
    [ContentTab]
    public partial IHtmlEncodedString Content { get; }
}
