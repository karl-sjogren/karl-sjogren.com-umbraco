using Microsoft.AspNetCore.Http;
using UmbracoBlog.Umbraco.Features.Pagination;

namespace UmbracoBlog.Umbraco.Tests.Features.Pagination;

public class PaginationHttpContextExtensionsTests {
    [Fact]
    public void SetCurrentPage_StoresPageForRequest() {
        var context = new DefaultHttpContext();

        context.SetCurrentPage(3);

        context.GetCurrentPage().ShouldBe(3);
        context.IsPaginationRequest().ShouldBeTrue();
    }

    [Fact]
    public void GetCurrentPage_NoPageStored_DefaultsToFirstPage() {
        var context = new DefaultHttpContext();

        context.GetCurrentPage().ShouldBe(1);
        context.IsPaginationRequest().ShouldBeFalse();
    }

    [Fact]
    public void GetCurrentPage_StoredValueIsNotInteger_DefaultsToFirstPage() {
        var context = new DefaultHttpContext();
        context.Items["UmbracoBlog.Pagination.Page"] = "3";

        context.GetCurrentPage().ShouldBe(1);
        context.IsPaginationRequest().ShouldBeTrue();
    }
}
