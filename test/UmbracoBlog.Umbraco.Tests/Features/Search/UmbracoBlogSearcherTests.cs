using Examine;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Search.Provider.Examine.Configuration;
using Umbraco.Cms.Search.Provider.Examine.Services;
using UmbracoBlog.Umbraco.Features.Search;

namespace UmbracoBlog.Umbraco.Tests.Features.Search;

public class UmbracoBlogSearcherTests {
    [Fact]
    public void SearchWithMinimumShouldMatch_ActiveIndexDoesNotExist_ReturnsEmptyResult() {
        // Arrange
        var examineManager = A.Fake<IExamineManager>();
        var activeIndexManager = A.Fake<IActiveIndexManager>();
        A.CallTo(() => activeIndexManager.ResolveActiveIndexName("published"))
            .Returns("published-physical");

        var searcher = new UmbracoBlogSearcher(
            examineManager,
            Options.Create(new SearcherOptions()),
            activeIndexManager,
#pragma warning disable CS0618
            A.Fake<IStopWordDetector>(),
#pragma warning restore CS0618
            NullLogger<UmbracoBlogSearcher>.Instance);

        // Act
        var result = searcher.SearchWithMinimumShouldMatch(
            "published",
            accessContext: null,
            "tags",
            ["umbraco", "csharp"],
            minimumNumberShouldMatch: 1,
            skip: 0,
            take: 10);

        // Assert
        result.Total.ShouldBe(0);
        result.Documents.ShouldBeEmpty();
    }
}
