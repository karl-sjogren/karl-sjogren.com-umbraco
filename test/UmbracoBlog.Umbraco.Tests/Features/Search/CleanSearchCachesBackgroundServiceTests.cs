using Microsoft.Extensions.Logging;
using Umbraco.Cms.Core.Search.Indexing;
using UmbracoBlog.Umbraco.Features.Search;

namespace UmbracoBlog.Umbraco.Tests.Features.Search;

public class CleanSearchCachesBackgroundServiceTests {
    [Fact]
    public async Task ExecuteAsync_CurrentImplementation_CompletesWithoutChangingIndexAsync() {
        // Arrange
        var indexDocumentService = A.Fake<IIndexDocumentService>();
        var service = new TestCleanSearchCachesBackgroundService(
            indexDocumentService,
            NullLogger<CleanSearchCachesBackgroundService>.Instance);

        // Act
        await service.ExecuteForTestAsync(TestCancellationToken);

        // Assert
        A.CallTo(() => indexDocumentService.DeleteAllAsync(TestCancellationToken))
            .MustNotHaveHappened();
    }

    private sealed class TestCleanSearchCachesBackgroundService(
            IIndexDocumentService indexDocumentService,
            ILogger<CleanSearchCachesBackgroundService> logger)
        : CleanSearchCachesBackgroundService(indexDocumentService, logger) {
        public Task ExecuteForTestAsync(CancellationToken cancellationToken) =>
            ExecuteAsync(cancellationToken);
    }
}
