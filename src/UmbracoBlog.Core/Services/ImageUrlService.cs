using System.Text;
using Microsoft.Extensions.Options;
using SixLabors.ImageSharp.Web;
using Umbraco.Cms.Core.Configuration.Models;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Core.Services;

public class ImageUrlService : IImageUrlService {
    private readonly ImagingSettings _umbracoImagingSettings;
    private readonly ILogger<ImageUrlService> _logger;

    public ImageUrlService(IOptionsSnapshot<ImagingSettings> umbracoImagingSettings, ILogger<ImageUrlService> logger) {
        _umbracoImagingSettings = umbracoImagingSettings.Value;
        _logger = logger;
    }

    public string BuildImageUrl(string baseUrl, string imageFormat, int? width = null, int? height = null, byte? quality = null) {
        var urlBuilder = new StringBuilder(baseUrl);

        _ = !baseUrl.Contains('?', StringComparison.Ordinal) ? urlBuilder.Append('?') : urlBuilder.Append('&');

        urlBuilder
            .Append("format=")
            .Append(imageFormat)
            .Append('&');

        if(width.HasValue) {
            urlBuilder
                .Append("width=")
                .Append(width)
                .Append('&');
        }

        if(height.HasValue) {
            urlBuilder
                .Append("height=")
                .Append(height)
                .Append('&');
        }

        if(quality.HasValue) {
            urlBuilder
                .Append("quality=")
                .Append(quality.Value)
                .Append('&');
        }

        return GetSignedUrl(urlBuilder.ToString(0, urlBuilder.Length - 1));
    }

    internal string GetSignedUrl(string url) {
        var hash = HMACUtilities.ComputeHMACSHA256(url, _umbracoImagingSettings.HMACSecretKey);

        var separator = !url.Contains('?', StringComparison.Ordinal) ? '?' : '&';
        return url + separator + "hmac=" + hash;
    }
}
