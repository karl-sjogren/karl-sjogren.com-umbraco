using Microsoft.Extensions.Options;
using SixLabors.ImageSharp.Web;
using Umbraco.Cms.Core.Configuration.Models;
using UmbracoBlog.Core.Services;

namespace UmbracoBlog.Core.Tests.Services;

public class ImageUrlServiceTests {
    private static readonly byte[] _hmacSecret = "test-secret"u8.ToArray();

    [Fact]
    public void BuildImageUrl_NoExistingQuery_AppendsAllOptionsAndSignsUrl() {
        // Arrange
        var service = CreateService();
        const string unsignedUrl = "https://example.com/image.jpg?format=webp&width=750&height=500&quality=80";

        // Act
        var result = service.BuildImageUrl(
            "https://example.com/image.jpg",
            "webp",
            width: 750,
            height: 500,
            quality: 80);

        // Assert
        result.ShouldBe(unsignedUrl + "&hmac=" + HMACUtilities.ComputeHMACSHA256(unsignedUrl, _hmacSecret));
    }

    [Fact]
    public void BuildImageUrl_ExistingQuery_UsesAmpersandAndOmitsNullOptions() {
        // Arrange
        var service = CreateService();
        const string unsignedUrl = "https://example.com/image.jpg?mode=crop&format=png";

        // Act
        var result = service.BuildImageUrl(
            "https://example.com/image.jpg?mode=crop",
            "png");

        // Assert
        result.ShouldBe(unsignedUrl + "&hmac=" + HMACUtilities.ComputeHMACSHA256(unsignedUrl, _hmacSecret));
    }

    [Fact]
    public void GetSignedUrl_UrlWithoutQuery_UsesQuestionMark() {
        // Arrange
        var service = CreateService();
        const string unsignedUrl = "https://example.com/image.jpg";

        // Act
        var result = service.GetSignedUrl(unsignedUrl);

        // Assert
        result.ShouldBe(unsignedUrl + "?hmac=" + HMACUtilities.ComputeHMACSHA256(unsignedUrl, _hmacSecret));
    }

    private static ImageUrlService CreateService() {
        var options = A.Fake<IOptionsSnapshot<ImagingSettings>>();
        A.CallTo(() => options.Value)
            .Returns(new ImagingSettings { HMACSecretKey = _hmacSecret });
        return new ImageUrlService(options, NullLogger<ImageUrlService>.Instance);
    }
}
