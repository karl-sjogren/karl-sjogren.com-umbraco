using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shorthand.UmbracoSearchTools.Controllers;
using Shorthand.UmbracoSearchTools.Models;
using Shorthand.UmbracoSearchTools.Services;

namespace Shorthand.UmbracoSearchTools.Tests.Controllers;

public class IndexValueCacheControllerTests {
    private readonly IIndexValueCacheService _indexValueCacheService = A.Fake<IIndexValueCacheService>();

    [Fact]
    public async Task ClearIndexValueCacheAsync_KnownIndex_ReturnsItemCountAsync() {
        A.CallTo(() => _indexValueCacheService.ClearAsync("Umb_Media", A<CancellationToken>._)).Returns(6L);

        var result = await CreateController().ClearIndexValueCacheAsync("Umb_Media", TestCancellationToken);

        var ok = result.ShouldBeOfType<OkObjectResult>();
        ok.Value.ShouldBe(new ClearIndexValueCacheResponseModel(6));
    }

    [Fact]
    public async Task ClearIndexValueCacheAsync_UnknownIndex_ReturnsNotFoundAsync() {
        A.CallTo(() => _indexValueCacheService.ClearAsync("Unknown_Index", A<CancellationToken>._)).Returns((long?)null);

        var result = await CreateController().ClearIndexValueCacheAsync("Unknown_Index", TestCancellationToken);

        result.ShouldBeOfType<NotFoundResult>();
    }

    [Fact]
    public async Task ClearIndexValueCacheAsync_PassesTheRequestCancellationTokenAsync() {
        using var cancellationTokenSource = new CancellationTokenSource();

        await CreateController().ClearIndexValueCacheAsync("Umb_Media", cancellationTokenSource.Token);

        A.CallTo(() => _indexValueCacheService.ClearAsync("Umb_Media", cancellationTokenSource.Token)).MustHaveHappenedOnceExactly();
    }

    private IndexValueCacheController CreateController() => new(_indexValueCacheService, NullLogger<IndexValueCacheController>.Instance) {
        ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
    };
}
