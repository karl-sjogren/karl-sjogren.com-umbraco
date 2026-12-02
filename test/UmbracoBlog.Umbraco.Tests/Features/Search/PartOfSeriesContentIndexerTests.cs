using Umbraco.Cms.Core.Extensions;
using Umbraco.Cms.Core.Models;
using UmbracoBlog.Umbraco.Features.Search;

namespace UmbracoBlog.Umbraco.Tests.Features.Search;

public class PartOfSeriesContentIndexerTests {
    [Fact]
    public async Task GetIndexFieldsAsync_ContentWithoutProperty_ReturnsNoFieldsAsync() {
        var content = A.Fake<IContentBase>();
        A.CallTo(() => content.HasProperty(Core.Documents.BlogPost.PropertyAliases.PartOfSeries))
            .Returns(false);

        var fields = await new PartOfSeriesContentIndexer().GetIndexFieldsAsync(
            content,
            [],
            true,
            TestCancellationToken);

        fields.ShouldBeEmpty();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("[]")]
    public async Task GetIndexFieldsAsync_PropertyHasNoSeries_ReturnsNoFieldsAsync(string? value) {
        var content = CreateContent(value);

        var fields = await new PartOfSeriesContentIndexer().GetIndexFieldsAsync(
            content,
            [],
            true,
            TestCancellationToken);

        fields.ShouldBeEmpty();
    }

    [Fact]
    public async Task GetIndexFieldsAsync_SeriesValues_ReturnsFirstSeriesKeywordAsync() {
        var seriesKey = Guid.NewGuid();
        var secondSeriesKey = Guid.NewGuid();
        var content = CreateContent($"[\"{seriesKey}\",\"{secondSeriesKey}\"]");

        var fields = await new PartOfSeriesContentIndexer().GetIndexFieldsAsync(
            content,
            [],
            true,
            TestCancellationToken);

        var field = fields.ShouldHaveSingleItem();
        field.FieldName.ShouldBe("UmbracoBlog_PartOfSeries");
        field.Value.Keywords.ShouldBe([seriesKey.AsKeyword()]);
        field.Culture.ShouldBeNull();
        field.Segment.ShouldBeNull();
    }

    [Fact]
    public async Task GetIndexFieldsAsync_InvalidJson_ThrowsJsonExceptionAsync() {
        var content = CreateContent("not-json");

        var action = () => new PartOfSeriesContentIndexer().GetIndexFieldsAsync(
            content,
            [],
            true,
            TestCancellationToken);

        await Should.ThrowAsync<System.Text.Json.JsonException>(action);
    }

    private static IContentBase CreateContent(string? value) {
        var content = A.Fake<IContentBase>();
        A.CallTo(() => content.HasProperty(Core.Documents.BlogPost.PropertyAliases.PartOfSeries))
            .Returns(true);
        A.CallTo(() => content.GetValue<string>(
                Core.Documents.BlogPost.PropertyAliases.PartOfSeries,
                A<string?>._,
                A<string?>._,
                A<bool>._))
            .Returns(value);
        return content;
    }
}
