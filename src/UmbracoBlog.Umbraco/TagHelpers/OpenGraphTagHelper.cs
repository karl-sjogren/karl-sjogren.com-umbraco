using System.Globalization;
using System.Net;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.Documents;
using UmbracoBlog.Core.Documents.Composites;
using UmbracoBlog.Core.ViewModels;

namespace UmbracoBlog.Umbraco.TagHelpers;

[HtmlTargetElement("open-graph", TagStructure = TagStructure.WithoutEndTag, Attributes = "content")]
public class OpenGraphTagHelper : TagHelper {
    public LayoutViewModel? Content { get; set; }

    private readonly IFriendlyPublishedContentHelper _friendlyPublishedContentHelper;
    private readonly IImageHelper _imageHelper;

    public OpenGraphTagHelper(
            IFriendlyPublishedContentHelper friendlyPublishedContentHelper,
            IImageHelper imageHelper) {
        _friendlyPublishedContentHelper = friendlyPublishedContentHelper;
        _imageHelper = imageHelper;
    }

    [ViewContext]
    public ViewContext? ViewContext { get; set; }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output) {
        output.TagName = null;

        if(Content?.Content is not IPublishedContent content || ViewContext is null) {
            return;
        }

        if(content is ISeoComposite seoContent) {
            if(!string.IsNullOrWhiteSpace(seoContent.SeoTitle)) {
                output.Content.AppendHtmlLine($@"<meta property=""og:title"" content=""{WebUtility.HtmlEncode(seoContent.SeoTitle)}"" />");
            } else {
                output.Content.AppendHtmlLine($@"<meta property=""og:title"" content=""{WebUtility.HtmlEncode(content.Name)}"" />");
            }

            if(!string.IsNullOrWhiteSpace(seoContent.SeoDescription)) {
                output.Content.AppendHtmlLine($@"<meta property=""og:description"" content=""{WebUtility.HtmlEncode(seoContent.SeoDescription)}"" />");
            }

            var seoImage = seoContent.SeoImage ?? Content.SiteSettings?.DefaultSeoImage;

            if(seoImage is not null) {
                var imageUrl = _friendlyPublishedContentHelper.MediaUrl(seoImage, mode: UrlMode.Absolute);
                output.Content.AppendHtmlLine($@"<meta property=""og:image"" content=""{WebUtility.HtmlEncode(imageUrl)}"" />");

                (var width, var height) = _imageHelper.GetImageDimensions(seoImage);
                if(width > 0 && height > 0) {
                    output.Content.AppendHtmlLine($@"<meta property=""og:image:width"" content=""{width}"" />");
                    output.Content.AppendHtmlLine($@"<meta property=""og:image:height"" content=""{height}"" />");
                }
            }
        } else {
            output.Content.AppendHtmlLine($@"<meta property=""og:title"" content=""{WebUtility.HtmlEncode(content.Name)}"" />");
        }

        output.Content.AppendHtmlLine($@"<meta property=""og:url"" content=""{WebUtility.HtmlEncode(Content.CanonicalUrl)}"" />");
        output.Content.AppendHtmlLine(@"<meta property=""og:locale"" content=""en_US"" />");

        if(!string.IsNullOrWhiteSpace(Content.SiteSettings?.SiteName)) {
            output.Content.AppendHtmlLine($@"<meta property=""og:site_name"" content=""{WebUtility.HtmlEncode(Content.SiteSettings.SiteName)}"" />");
        }

        if(content is BlogPost blogPost) {
            output.Content.AppendHtmlLine(@"<meta property=""og:type"" content=""article"" />");

            output.Content.AppendHtmlLine($@"<meta property=""article:published_time"" content=""{FormatDate(blogPost.PublishDate)}"" />");
            if(blogPost.ModifiedDate is not null && blogPost.ModifiedDate != DateTime.MinValue) {
                output.Content.AppendHtmlLine($@"<meta property=""article:modified_time"" content=""{FormatDate(blogPost.ModifiedDate.Value)}"" />");
            }

            foreach(var tag in blogPost.Tags ?? []) {
                output.Content.AppendHtmlLine($@"<meta property=""article:tag"" content=""{WebUtility.HtmlEncode(tag)}"" />");
            }
        } else {
            output.Content.AppendHtmlLine(@"<meta property=""og:type"" content=""website"" />");
        }

        // Technically not part of Open Graph, but useful for Twitter cards
        output.Content.AppendHtmlLine(@"<meta name=""twitter:card"" content=""summary_large_image"" />");
    }

    private static string FormatDate(DateTime date) =>
        date.ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
}
