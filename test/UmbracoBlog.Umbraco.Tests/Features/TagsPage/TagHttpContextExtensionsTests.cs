using Microsoft.AspNetCore.Http;
using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagHttpContextExtensionsTests {
    [Fact]
    public void SetTagSlug_StoresTagForRequest() {
        // Arrange
        var context = new DefaultHttpContext();

        // Act
        context.SetTagSlug("umbraco");

        // Assert
        context.GetTagSlug().ShouldBe("umbraco");
        context.IsTagDetailsRequest().ShouldBeTrue();
    }

    [Fact]
    public void GetTagSlug_NoTagStored_ReturnsNull() {
        // Arrange
        var context = new DefaultHttpContext();

        // Act
        var result = context.GetTagSlug();

        // Assert
        result.ShouldBeNull();
        context.IsTagDetailsRequest().ShouldBeFalse();
    }

    [Fact]
    public void GetTagSlug_StoredValueIsNotString_ReturnsNullButDetectsTagRequest() {
        // Arrange
        var context = new DefaultHttpContext();
        context.Items["UmbracoBlog.TagsPage.Tag"] = 42;

        // Act
        var result = context.GetTagSlug();

        // Assert
        result.ShouldBeNull();
        context.IsTagDetailsRequest().ShouldBeTrue();
    }
}
