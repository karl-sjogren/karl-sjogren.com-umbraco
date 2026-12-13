using Umbraco.Cms.Core.Routing;
using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagsPagePathTests {
    [Theory]
    [InlineData("/tags/schema.org", "/tags", "schema.org")]
    [InlineData("/tags/cool-tag/", "/tags", "cool-tag")]
    [InlineData("/nested/topics/cool-tag", "/nested/topics", "cool-tag")]
    [InlineData("/cool-tag", "/", "cool-tag")]
    public void TrySplit_PathWithParent_ReturnsParentAndTag(string absolutePath, string expectedParentPath, string expectedTag) {
        // Act
        var result = TagsPagePath.TrySplit(absolutePath, null, out var parentPath, out var tag);

        // Assert
        result.ShouldBeTrue();
        parentPath.ShouldBe(expectedParentPath);
        tag.ShouldBe(expectedTag);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("")]
    public void TrySplit_RootPath_ReturnsFalse(string absolutePath) {
        // Act
        var result = TagsPagePath.TrySplit(absolutePath, null, out var parentPath, out var tag);

        // Assert
        result.ShouldBeFalse();
        parentPath.ShouldBeNull();
        tag.ShouldBeNull();
    }

    [Fact]
    public void TrySplit_Domain_SplitsPathRelativeToDomain() {
        // Arrange
        var uri = new Uri("https://example.com/sv/tags/schema.org");
        var domain = new DomainAndUri(new Domain(1, "example.com/sv", 42, "sv-SE", false, 0), uri);

        // Act
        var result = TagsPagePath.TrySplit(uri.AbsolutePath, domain, out var parentPath, out var tag);

        // Assert
        result.ShouldBeTrue();
        parentPath.ShouldBe("/tags");
        tag.ShouldBe("schema.org");
    }
}
