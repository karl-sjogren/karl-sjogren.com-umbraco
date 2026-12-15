using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using Umbraco.Cms.Core.Models;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Documents.Composites;

[UCFDocument(
    "SEO Composite",
    Icon = UmbracoIcons.Search)]
[UCFFolderPath("Compositions")]
public partial class SeoComposite {
    [UCFProperty(
        "SEO Title",
        UmbracoBlogTextDataType.Alias,
        SortOrder = 0,
        Mandatory = false)]
    [UCFDescription("The SEO title for the page.")]
    [SeoTab]
    public partial string SeoTitle { get; }

    [UCFProperty(
        "SEO Description",
        UmbracoBlogTextDataType.Alias,
        SortOrder = 1,
        Mandatory = false)]
    [UCFDescription("The SEO description for the page.")]
    [SeoTab]
    public partial string SeoDescription { get; }

    [UCFProperty(
        "SEO Image",
        DataTypeKey = UmbracoConstants.DataTypes.Guids.MediaPicker3SingleImage,
        SortOrder = 2,
        Mandatory = false)]
    [UCFDescription("The SEO image for the page.")]
    [SeoTab]
    public partial MediaWithCrops? SeoImage { get; }

    [UCFProperty(
        "Block Search Engine Indexing",
        UmbracoBlogBooleanDataType.Alias,
        SortOrder = 3,
        Mandatory = false)]
    [UCFDescription("Whether to block search engine indexing for the page.")]
    [SeoTab]
    public partial bool BlockSearchEngineIndexing { get; }
}

[AttributeUsage(AttributeTargets.Property, Inherited = false, AllowMultiple = false)]
internal sealed class SeoTabAttribute()
    : UCFTabAttribute("SEO", 0);
