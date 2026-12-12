using Microsoft.AspNetCore.Http;
using UmbracoBlog.Umbraco.Features.Pagination;

namespace UmbracoBlog.Umbraco.Tests.Features.Pagination;

public class PaginationHttpContextExtensionsTests {
    [Fact]
    public void SetCurrentPage_StoresPageForRequest() {
        // Arrange
        var context = new DefaultHttpContext();

        // Act
        context.SetCurrentPage(3);

        // Assert
        context.GetCurrentPage().ShouldBe(3);
        context.IsPaginationRequest().ShouldBeTrue();
    }

    [Fact]
    public void GetCurrentPage_NoPageStored_DefaultsToFirstPage() {
        // Arrange
        var context = new DefaultHttpContext();

        // Act
        var result = context.GetCurrentPage();

        // Assert
        result.ShouldBe(1);
        context.IsPaginationRequest().ShouldBeFalse();
    }

    [Fact]
    public void GetCurrentPage_StoredValueIsNotInteger_DefaultsToFirstPage() {
        // Arrange
        var context = new DefaultHttpContext();
        context.Items["UmbracoBlog.Pagination.Page"] = "3";

        // Act
        var result = context.GetCurrentPage();

        // Assert
        result.ShouldBe(1);
        context.IsPaginationRequest().ShouldBeTrue();
    }
}
