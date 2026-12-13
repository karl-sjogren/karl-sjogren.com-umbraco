using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Strings;
using UmbracoBlog.Core.Elements;
using UmbracoBlog.Core.Services;

namespace UmbracoBlog.Core.Tests.Services;

public class ReadingTimeCalculatorTests {
    [Fact]
    public void Calculate_NullContent_ReturnsOneMinute() {
        // Arrange
        var calculator = new ReadingTimeCalculator();

        // Act
        var result = calculator.Calculate(null);

        // Assert
        result.ShouldBe(TimeSpan.FromMinutes(1));
    }

    [Fact]
    public void Calculate_EmptyContent_ReturnsOneMinute() {
        // Arrange
        var calculator = new ReadingTimeCalculator();

        // Act
        var result = calculator.Calculate(CreateBlockList());

        // Assert
        result.ShouldBe(TimeSpan.FromMinutes(1));
    }

    [Theory]
    [InlineData(230, 1)]
    [InlineData(231, 2)]
    [InlineData(460, 2)]
    [InlineData(1200, 6)]
    public void Calculate_TextOnly_RoundsUpToWholeMinutes(int wordCount, int expectedMinutes) {
        // Arrange
        var content = CreateBlockList(CreateContentBlock(CreateParagraph(wordCount)));
        var calculator = new ReadingTimeCalculator();

        // Act
        var result = calculator.Calculate(content);

        // Assert
        result.ShouldBe(TimeSpan.FromMinutes(expectedMinutes));
    }

    [Fact]
    public void Calculate_MixedContent_CombinesAllBlockTypes() {
        // Arrange
        // 1200 words (313s) + 40 code lines (120s) + 2 images (12s + 11s) = 456s, rounded up to 8 minutes
        var content = CreateBlockList(
            CreateContentBlock(CreateParagraph(1200)),
            CreateCodeBlock(string.Join('\n', Enumerable.Repeat("var x = 1;", 40))),
            CreateImageBlock(),
            CreateImageBlock());
        var calculator = new ReadingTimeCalculator();

        // Act
        var result = calculator.Calculate(content);

        // Assert
        result.ShouldBe(TimeSpan.FromMinutes(8));
    }

    [Fact]
    public void CalculateSeconds_NullContent_ReturnsZero() {
        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(null);

        // Assert
        result.ShouldBe(0);
    }

    [Fact]
    public void CalculateSeconds_ContentBlocks_CountsWordsAcrossBlocks() {
        // Arrange
        var content = CreateBlockList(
            CreateContentBlock(CreateParagraph(100)),
            CreateContentBlock(CreateParagraph(130)));

        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(content);

        // Assert
        result.ShouldBe(60, tolerance: 0.001);
    }

    [Fact]
    public void CalculateSeconds_NoticeBlock_CountsWords() {
        // Arrange
        var content = CreateBlockList(CreateNoticeBlock(CreateParagraph(23)));

        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(content);

        // Assert
        result.ShouldBe(23 * 60 / ReadingTimeCalculator.WordsPerMinute, tolerance: 0.001);
    }

    [Fact]
    public void CalculateSeconds_CodeBlock_CountsNonEmptyLines() {
        // Arrange
        var content = CreateBlockList(CreateCodeBlock("var a = 1;\r\n\r\nvar b = 2;\n   \nvar c = 3;\n"));

        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(content);

        // Assert
        result.ShouldBe(3 * ReadingTimeCalculator.SecondsPerCodeLine);
    }

    [Fact]
    public void CalculateSeconds_MermaidBlocks_UsesFixedTimePerDiagram() {
        // Arrange
        var content = CreateBlockList(CreateMermaidBlock(), CreateMermaidBlock());

        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(content);

        // Assert
        result.ShouldBe(2 * ReadingTimeCalculator.SecondsPerDiagram);
    }

    [Fact]
    public void CalculateSeconds_ImageGallery_CountsImagesAndDescriptions() {
        // Arrange
        // Three images (12s + 11s + 10s) and 23 words of descriptions (6s)
        var gallery = CreateImageGalleryBlock(
            CreateGalleryImage(CreateParagraph(10)),
            CreateGalleryImage(CreateParagraph(13)),
            CreateGalleryImage(null));
        var content = CreateBlockList(gallery);

        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(content);

        // Assert
        result.ShouldBe(39, tolerance: 0.001);
    }

    [Fact]
    public void CalculateSeconds_ImagesAndGallery_ContinuesImageSequence() {
        // Arrange
        // The gallery images follow the standalone image: 12s, then 11s and 10s
        var content = CreateBlockList(
            CreateImageBlock(),
            CreateImageGalleryBlock(CreateGalleryImage(null), CreateGalleryImage(null)));

        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(content);

        // Assert
        result.ShouldBe(33);
    }

    [Fact]
    public void CalculateSeconds_UnknownBlockType_IsIgnored() {
        // Arrange
        var content = CreateBlockList(A.Fake<IPublishedElement>());

        // Act
        var result = ReadingTimeCalculator.CalculateSeconds(content);

        // Assert
        result.ShouldBe(0);
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("", 0)]
    [InlineData("   ", 0)]
    [InlineData("one two three", 3)]
    [InlineData("<p>one</p><p>two</p>", 2)]
    [InlineData("<p>Read <a href=\"https://example.com/some-long-url\">this link</a> now.</p>", 4)]
    [InlineData("<p>Tom&nbsp;&amp;&nbsp;Jerry</p>", 3)]
    [InlineData("<p><code>var x</code> is <strong>bold</strong></p>", 4)]
    [InlineData("<img src=\"a.png\" alt=\"several words here\" />", 0)]
    public void CountWords_Input_ReturnsWordCount(string? input, int expected) {
        // Act
        var result = ReadingTimeCalculator.CountWords(input);

        // Assert
        result.ShouldBe(expected);
    }

    [Theory]
    [InlineData(null, 0)]
    [InlineData("", 0)]
    [InlineData("single line", 1)]
    [InlineData("a\nb\nc", 3)]
    [InlineData("a\r\nb\r\n", 2)]
    [InlineData("a\n\n\n  \nb", 2)]
    public void CountLines_Input_ReturnsNonEmptyLineCount(string? input, int expected) {
        // Act
        var result = ReadingTimeCalculator.CountLines(input);

        // Assert
        result.ShouldBe(expected);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 12)]
    [InlineData(2, 23)]
    [InlineData(9, 72)]
    [InlineData(10, 75)]
    [InlineData(12, 81)]
    public void GetImageSeconds_ImageCount_DecreasesPerImageDownToMinimum(int imageCount, double expected) {
        // Act
        var result = ReadingTimeCalculator.GetImageSeconds(imageCount);

        // Assert
        result.ShouldBe(expected);
    }

    private static string CreateParagraph(int wordCount) =>
        $"<p>{string.Join(' ', Enumerable.Repeat("word", wordCount))}</p>";

    private static BlockListModel CreateBlockList(params IPublishedElement[] elements) =>
        new([.. elements.Select(element => new BlockListItem(Guid.NewGuid(), element, null, null))]);

    private static ContentBlock CreateContentBlock(string html) {
        var element = A.Fake<IPublishedElement>();
        SetupProperty(element, ContentBlock.PropertyAliases.Content, new HtmlEncodedString(html));

        return new ContentBlock(element, A.Fake<IPublishedValueFallback>());
    }

    private static NoticeBlock CreateNoticeBlock(string text) {
        var element = A.Fake<IPublishedElement>();
        SetupProperty(element, NoticeBlock.PropertyAliases.Text, text);

        return new NoticeBlock(element, A.Fake<IPublishedValueFallback>());
    }

    private static CodeBlock CreateCodeBlock(string code) {
        var element = A.Fake<IPublishedElement>();
        SetupProperty(element, CodeBlock.PropertyAliases.Code, code);

        return new CodeBlock(element, A.Fake<IPublishedValueFallback>());
    }

    private static ImageBlock CreateImageBlock() =>
        new(
            A.Fake<IPublishedElement>(),
            A.Fake<IPublishedValueFallback>());

    private static MermaidBlock CreateMermaidBlock() =>
        new(
            A.Fake<IPublishedElement>(),
            A.Fake<IPublishedValueFallback>());

    private static ImageGalleryBlock CreateImageGalleryBlock(params IPublishedElement[] images) {
        var element = A.Fake<IPublishedElement>();
        SetupProperty(element, ImageGalleryBlock.PropertyAliases.Images, CreateBlockList(images));

        return new ImageGalleryBlock(element, A.Fake<IPublishedValueFallback>());
    }

    private static ImageGalleryImageBlock CreateGalleryImage(string? description) {
        var element = A.Fake<IPublishedElement>();
        SetupProperty(element, ImageGalleryImageBlock.PropertyAliases.Description, description ?? string.Empty);

        return new ImageGalleryImageBlock(element, A.Fake<IPublishedValueFallback>());
    }

    private static void SetupProperty(IPublishedElement element, string alias, object value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => element.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }
}
