using Umbraco.Cms.Core.Models;
using UmbracoBlog.Umbraco.Features.Search;

namespace UmbracoBlog.Umbraco.Tests.Features.Search;

public class ContentTypeAliasContentIndexerTests {
    [Fact]
    public async Task GetIndexFieldsAsync_Content_ReturnsContentTypeAliasFieldAsync() {
        var content = A.Fake<IContentBase>();
        var contentType = A.Fake<ISimpleContentType>();
        A.CallTo(() => content.ContentType).Returns(contentType);
        A.CallTo(() => contentType.Alias).Returns("blogPost");

        var fields = await new ContentTypeAliasContentIndexer().GetIndexFieldsAsync(
            content,
            [],
            true,
            TestCancellationToken);

        var field = fields.ShouldHaveSingleItem();
        field.FieldName.ShouldBe("UmbracoBlog_ContentTypeAlias");
        field.Value.Keywords.ShouldBe(["blogPost"]);
        field.Culture.ShouldBeNull();
        field.Segment.ShouldBeNull();
    }
}
