using System.Text;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.ObjectPool;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.PropertyEditors.ValueConverters;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.TagHelpers;

namespace UmbracoBlog.Umbraco.Tests.TagHelpers;

public class MediaPictureTagHelperTests {
    private readonly IFriendlyPublishedContentHelper _friendlyContentHelper = A.Fake<IFriendlyPublishedContentHelper>();
    private readonly IImageUrlService _imageUrlService = A.Fake<IImageUrlService>();

    private readonly ObjectPool<StringBuilder> _stringBuilderPool =
        new DefaultObjectPoolProvider().Create(new StringBuilderPooledObjectPolicy());

    [Fact]
    public void Process_MediaNotProvided_RemovesTagWithoutOutput() {
        // Arrange
        var context = CreateContext();
        var output = CreateOutput();

        var tagHelper = CreateTagHelper();

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
    }

    [Fact]
    public void Process_ModelIsNotMedia_RemovesTagWithoutOutput() {
        // Arrange
        var context = CreateContext();
        var output = CreateOutput();

        var tagHelper = CreateTagHelper();
        tagHelper.Media = CreateModelExpression(new object());

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
    }

    [Fact]
    public void Process_MediaUrlIsUnavailable_RemovesTagWithoutOutput() {
        // Arrange
        var media = CreateMedia();
        A.CallTo(() => _friendlyContentHelper.Url(media, A<string?>._, A<UrlMode>._))
            .Returns(null!);

        var context = CreateContext();
        var output = CreateOutput();

        var tagHelper = CreateTagHelper(media);

        // Act
        tagHelper.Process(context, output);

        // Assert
        output.Content.GetContent().ShouldBeEmpty();
        A.CallTo(() => _imageUrlService.BuildImageUrl(
                A<string>._!,
                A<string>._!,
                A<int?>._,
                A<int?>._,
                A<byte?>._))
            .MustNotHaveHappened();
    }

    [Fact]
    public void Process_Image_GeneratesResponsivePictureAndLazyImage() {
        // Arrange
        var media = CreateMedia();
        const string imageUrl = "https://example.com/image.jpg?name=one&size=two";
        A.CallTo(() => _friendlyContentHelper.Url(media, A<string?>._, A<UrlMode>._))
            .Returns(imageUrl);
        SetExtension(media, "PNG");

        A.CallTo(() => _imageUrlService.BuildImageUrl(
                imageUrl,
                A<string>._!,
                A<int?>._,
                A<int?>._,
                A<byte?>._))
            .ReturnsLazily(call => $"{imageUrl}&format={call.GetArgument<string>(1)}&width={call.GetArgument<int?>(2)}");

        var context = CreateContext();
        var output = CreateOutput();

        var tagHelper = CreateTagHelper(media);
        tagHelper.AltText = "A <great> \"image\"";
        tagHelper.Quality = 80;
        tagHelper.Lazy = true;

        // Act
        tagHelper.Process(context, output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain("<picture>");
        html.ShouldContain("<source srcset=\"https://example.com/image.jpg?name=one&amp;size=two&amp;format=webp&amp;width=750\"");
        html.ShouldContain("type=\"image/webp\" media=\"(min-width: 800px)\"");
        html.ShouldContain("type=\"image/png\" media=\"(min-width: 400px)\"");
        html.ShouldContain("<img src=\"https://example.com/image.jpg?name=one&amp;size=two\" alt=\"A &lt;great&gt; &quot;image&quot;\"");
        html.ShouldContain("loading=\"lazy\"");
        A.CallTo(() => _imageUrlService.BuildImageUrl(
                imageUrl,
                A<string>._!,
                A<int?>._,
                null,
                (byte?)80))
            .MustHaveHappened(6, Times.Exactly);
    }

    [Theory]
    [InlineData("jpg", "image/jpeg", "jpg")]
    [InlineData("jpeg", "image/jpeg", "jpeg")]
    [InlineData("png", "image/png", "png")]
    [InlineData("webp", "image/webp", "webp")]
    [InlineData("gif", "image/jpeg", "jpg")]
    [InlineData(null, "image/jpeg", "jpg")]
    public void Process_Extension_UsesExpectedOriginalSource(
        string? extension,
        string expectedContentType,
        string expectedFormat) {
        // Arrange
        var media = CreateMedia();
        A.CallTo(() => _friendlyContentHelper.Url(media, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/image");
        SetExtension(media, extension);

        A.CallTo(() => _imageUrlService.BuildImageUrl(
                A<string>._!,
                A<string>._!,
                A<int?>._,
                A<int?>._,
                A<byte?>._))
            .ReturnsLazily(call => $"generated-{call.GetArgument<string>(1)}");

        var context = CreateContext();
        var output = CreateOutput();

        var tagHelper = CreateTagHelper(media);

        // Act
        tagHelper.Process(context, output);

        // Assert
        var html = output.Content.GetContent();
        html.ShouldContain($"srcset=\"generated-{expectedFormat}\" type=\"{expectedContentType}\" media=\"(min-width: 800px)\"");
    }

    [Fact]
    public void AppendSourceTag_Value_EncodesUrl() {
        // Arrange
        var builder = new StringBuilder();

        // Act
        MediaPictureTagHelper.AppendSourceTag(
            builder,
            "https://example.com/image?one=1&two=2",
            "image/png",
            400);

        // Assert
        builder.ToString().ShouldBe(
            "  <source srcset=\"https://example.com/image?one=1&amp;two=2\" type=\"image/png\" media=\"(min-width: 400px)\" />" + Environment.NewLine);
    }

    private MediaPictureTagHelper CreateTagHelper(MediaWithCrops? media = null) =>
        new(
            _friendlyContentHelper,
            _imageUrlService,
            _stringBuilderPool,
            NullLogger<MediaPictureTagHelper>.Instance) {
            Media = media is null ? null : CreateModelExpression(media)
        };

    private static ModelExpression CreateModelExpression(object model) {
        var metadataProvider = new EmptyModelMetadataProvider();
        var explorer = metadataProvider.GetModelExplorerForType(model.GetType(), model);
        return new ModelExpression(nameof(MediaPictureTagHelper.Media), explorer);
    }

    private static MediaWithCrops CreateMedia() =>
        new(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>(),
            A.Fake<ImageCropperValue>());

    private void SetExtension(MediaWithCrops media, string? extension) =>
        A.CallTo(() => _friendlyContentHelper.Value<string>(
                media,
                "umbracoExtension",
                A<string?>._,
                A<string?>._,
                A<Fallback>._,
                A<string?>._))
            .Returns(extension);

    private static TagHelperContext CreateContext() =>
        new([], new Dictionary<object, object>(), "test");

    private static TagHelperOutput CreateOutput() =>
        new(
            "media-picture",
            [],
            (_, _) => Task.FromResult<TagHelperContent>(new DefaultTagHelperContent()));
}
