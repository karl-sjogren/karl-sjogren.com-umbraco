using System.Net;
using System.Text;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.ObjectPool;
using Shorthand.UmbracoHelpers;
using SixLabors.ImageSharp.Processing;
using Umbraco.Cms.Core.Models;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.TagHelpers;

[HtmlTargetElement("media-picture", TagStructure = TagStructure.WithoutEndTag, Attributes = "media")]
public class MediaPictureTagHelper : TagHelper {
    private readonly IFriendlyPublishedContentHelper _friendlyPublishedContentHelper;
    private readonly ObjectPool<StringBuilder> _stringBuilderPool;
    private readonly IImageUrlService _imageUrlService;
    private readonly ILogger<MediaPictureTagHelper> _logger;

    public MediaPictureTagHelper(
            IFriendlyPublishedContentHelper friendlyPublishedContentHelper,
            IImageUrlService imageUrlService,
            [FromKeyedServices(InjectedServiceKeys.PictureTagHelperStringBuilderPool)] ObjectPool<StringBuilder> stringBuilderPool,
            ILogger<MediaPictureTagHelper> logger) {
        _friendlyPublishedContentHelper = friendlyPublishedContentHelper;
        _imageUrlService = imageUrlService;
        _stringBuilderPool = stringBuilderPool;
        _logger = logger;
    }

    public ModelExpression? Media { get; set; }
    public byte? Quality { get; set; }
    public ResizeMode? ResizeMode { get; set; }
    public bool Lazy { get; set; }

    [HtmlAttributeName("alt")]
    public string? AltText { get; set; }

    public string? Style { get; set; }

    [ViewContext]
    public ViewContext? ViewContext { get; set; }

    public override void Process(TagHelperContext context, TagHelperOutput output) {
        output.TagName = null;

        if(Media is null) {
            return;
        }

        var media = Media.Model as MediaWithCrops;
        if(media is null) {
            return;
        }

        OutputPictureElement(output, media);
    }

    private void OutputPictureElement(TagHelperOutput output, MediaWithCrops media) {
        var imageUrl = _friendlyPublishedContentHelper.Url(media);
        if(imageUrl is null) {
            return;
        }

        var (extension, mimeType) = GetContentType(media);

        extension = extension.ToLowerInvariant();

        var sb = _stringBuilderPool.Get();
        try {
            sb.AppendLine("<picture>");

            AppendSourceTag(sb, _imageUrlService.BuildImageUrl(imageUrl, "webp", width: 750, quality: Quality), "image/webp", 800);
            AppendSourceTag(sb, _imageUrlService.BuildImageUrl(imageUrl, extension, width: 750, quality: Quality), mimeType, 800);

            AppendSourceTag(sb, _imageUrlService.BuildImageUrl(imageUrl, "webp", width: 450, quality: Quality), "image/webp", 400);
            AppendSourceTag(sb, _imageUrlService.BuildImageUrl(imageUrl, extension, width: 450, quality: Quality), mimeType, 400);

            AppendSourceTag(sb, _imageUrlService.BuildImageUrl(imageUrl, "webp", width: 250, quality: Quality), "image/webp", 0);
            AppendSourceTag(sb, _imageUrlService.BuildImageUrl(imageUrl, extension, width: 250, quality: Quality), mimeType, 0);

            sb.AppendLine($@"  <img src=""{WebUtility.HtmlEncode(imageUrl)}"" alt=""{WebUtility.HtmlEncode(AltText)}"" style=""{WebUtility.HtmlEncode(Style)}"" ");

            if(Lazy) {
                sb.Append("loading=\"lazy\" ");
            }

            sb.Append("/>");

            sb.AppendLine("</picture>");

            output.Content.SetHtmlContent(sb.ToString());
        } finally {
            _stringBuilderPool.Return(sb);
        }
    }

    internal static StringBuilder AppendSourceTag(StringBuilder sb, string imageUrl, string contentType, int minWidth) {
        return sb.AppendLine($@"  <source srcset=""{WebUtility.HtmlEncode(imageUrl)}"" type=""{contentType}"" media=""(min-width: {minWidth}px)"" />");
    }

    private (string extension, string contentType) GetContentType(MediaWithCrops media) {
        var extension = _friendlyPublishedContentHelper.Value<string>(media, "umbracoExtension")?.ToUpperInvariant();
        if(extension is null) {
            return ("JPG", "image/jpeg");
        }

        return extension switch {
            "JPG" or "JPEG" => (extension, "image/jpeg"),
            "PNG" => (extension, "image/png"),
            "WEBP" => (extension, "image/webp"),
            _ => ("JPG", "image/jpeg"),
        };
    }
}
