using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Strings;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Documents;

[UCFDocument(
    "Error Page",
    Icon = UmbracoIcons.ApplicationError,
    AllowAsRoot = false,
    DefaultTemplateAlias = UmbracoTemplates.ErrorPage.Index,
    AllowedTemplateAliases = new[] { UmbracoTemplates.ErrorPage.Index })]
[UCFComposite(typeof(Composites.SeoComposite))]
public partial class ErrorPage {
    [UCFProperty(
        "Main heading",
        UmbracoBlogTextDataType.Alias,
        SortOrder = 1,
        Mandatory = true)]
    [UCFDescription("The main heading for the error page.")]
    [ContentTab]
    public partial string MainHeading { get; }

    [UCFProperty("Content",
        UmbracoBlogRichTextDataType.Alias,
        LabelOnTop = true, SortOrder = 2)]
    [ContentTab]
    public partial IHtmlEncodedString Content { get; }
}
