using Microsoft.AspNetCore.Http;
using UmbracoBlog.Umbraco.Features.TagsPage;

namespace UmbracoBlog.Umbraco.Tests.Features.TagsPage;

public class TagHttpContextExtensionsTests {
    [Fact]
    public void SetTagSlug_StoresTagForRequest() {
        var context = new DefaultHttpContext();

        context.SetTagSlug("umbraco");

        context.GetTagSlug().ShouldBe("umbraco");
        context.IsTagDetailsRequest().ShouldBeTrue();
    }

    [Fact]
    public void GetTagSlug_NoTagStored_ReturnsNull() {
        var context = new DefaultHttpContext();

        context.GetTagSlug().ShouldBeNull();
        context.IsTagDetailsRequest().ShouldBeFalse();
    }

    [Fact]
    public void GetTagSlug_StoredValueIsNotString_ReturnsNullButDetectsTagRequest() {
        var context = new DefaultHttpContext();
        context.Items["UmbracoBlog.TagsPage.Tag"] = 42;

        context.GetTagSlug().ShouldBeNull();
        context.IsTagDetailsRequest().ShouldBeTrue();
    }
}
