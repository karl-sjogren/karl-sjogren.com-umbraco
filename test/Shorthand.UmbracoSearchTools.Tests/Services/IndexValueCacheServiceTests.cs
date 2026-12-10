using Microsoft.Extensions.Options;
using Shorthand.UmbracoSearchTools.Services;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.Entities;
using Umbraco.Cms.Core.Persistence.Querying;
using Umbraco.Cms.Core.Search;
using Umbraco.Cms.Core.Search.Configuration;
using Umbraco.Cms.Core.Search.Indexing;
using Umbraco.Cms.Core.Services;

namespace Shorthand.UmbracoSearchTools.Tests.Services;

public class IndexValueCacheServiceTests {
    private readonly IIndexDocumentService _indexDocumentService = A.Fake<IIndexDocumentService>();
    private readonly IEntityService _entityService = A.Fake<IEntityService>();
    private readonly IndexOptions _indexOptions = new();

    [Fact]
    public async Task ClearAsync_UnknownIndex_ReturnsNullAndDeletesNothingAsync() {
        var service = CreateService();

        var result = await service.ClearAsync("Unknown_Index", TestCancellationToken);

        result.ShouldBeNull();
        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>._, A<bool>._, A<CancellationToken>._)).MustNotHaveHappened();
        A.CallTo(() => _indexDocumentService.DeleteAllAsync(A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ClearAsync_PublishedContentIndex_DeletesPublishedEntriesForItsItemsAsync() {
        _indexOptions.RegisterContentIndex<IIndexer, ISearcher, IPublishedContentChangeStrategy>("Published", UmbracoObjectTypes.Document);
        var keys = SetupEntities(UmbracoObjectTypes.Document, 3);

        var result = await CreateService().ClearAsync("Published", TestCancellationToken);

        result.ShouldBe(3);
        A.CallTo(() => _indexDocumentService.DeleteAsync(
                A<Guid[]>.That.IsSameSequenceAs(keys),
                true,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>._, false, A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ClearAsync_DraftContentIndex_DeletesDraftEntriesForItsItemsAsync() {
        _indexOptions.RegisterContentIndex<IIndexer, ISearcher, IDraftContentChangeStrategy>("Draft", UmbracoObjectTypes.Media);
        var keys = SetupEntities(UmbracoObjectTypes.Media, 2);

        var result = await CreateService().ClearAsync("Draft", TestCancellationToken);

        result.ShouldBe(2);
        A.CallTo(() => _indexDocumentService.DeleteAsync(
                A<Guid[]>.That.IsSameSequenceAs(keys),
                false,
                A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>._, true, A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ClearAsync_IndexWithSeveralObjectTypes_ClearsEveryObjectTypeAsync() {
        _indexOptions.RegisterContentIndex<IIndexer, ISearcher, IDraftContentChangeStrategy>(
            "Mixed",
            UmbracoObjectTypes.Document,
            UmbracoObjectTypes.Member);
        var documentKeys = SetupEntities(UmbracoObjectTypes.Document, 2);
        var memberKeys = SetupEntities(UmbracoObjectTypes.Member, 1);

        var result = await CreateService().ClearAsync("Mixed", TestCancellationToken);

        result.ShouldBe(3);
        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>.That.IsSameSequenceAs(documentKeys), false, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>.That.IsSameSequenceAs(memberKeys), false, A<CancellationToken>._))
            .MustHaveHappenedOnceExactly();
    }

    [Fact]
    public async Task ClearAsync_MoreItemsThanOnePage_DeletesInBatchesOfAThousandAsync() {
        _indexOptions.RegisterContentIndex<IIndexer, ISearcher, IPublishedContentChangeStrategy>("Large", UmbracoObjectTypes.Document);
        SetupEntities(UmbracoObjectTypes.Document, 2500);
        var batchSizes = new List<int>();
        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>._, A<bool>._, A<CancellationToken>._))
            .Invokes((Guid[] ids, bool _, CancellationToken _) => batchSizes.Add(ids.Length));

        var result = await CreateService().ClearAsync("Large", TestCancellationToken);

        result.ShouldBe(2500);
        batchSizes.ShouldBe([1000, 1000, 500]);
    }

    [Fact]
    public async Task ClearAsync_IndexWithoutItems_ReturnsZeroAndDeletesNothingAsync() {
        _indexOptions.RegisterContentIndex<IIndexer, ISearcher, IDraftContentChangeStrategy>("Empty", UmbracoObjectTypes.Member);
        SetupEntities(UmbracoObjectTypes.Member, 0);

        var result = await CreateService().ClearAsync("Empty", TestCancellationToken);

        result.ShouldBe(0);
        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>._, A<bool>._, A<CancellationToken>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ClearAsync_CancelledToken_ThrowsWithoutDeletingAsync() {
        _indexOptions.RegisterContentIndex<IIndexer, ISearcher, IDraftContentChangeStrategy>("Draft", UmbracoObjectTypes.Media);
        SetupEntities(UmbracoObjectTypes.Media, 2);

        await Should.ThrowAsync<OperationCanceledException>(
            () => CreateService().ClearAsync("Draft", new CancellationToken(canceled: true)));

        A.CallTo(() => _indexDocumentService.DeleteAsync(A<Guid[]>._, A<bool>._, A<CancellationToken>._)).MustNotHaveHappened();
    }

    private IndexValueCacheService CreateService() =>
        new(_indexDocumentService, _entityService, Options.Create(_indexOptions));

    /// <summary>
    /// Makes the entity service page through <paramref name="count"/> entities of the object type, the same way
    /// the database does, and returns their keys in order.
    /// </summary>
    private Guid[] SetupEntities(UmbracoObjectTypes objectType, int count) {
        var entities = Enumerable
            .Range(0, count)
            .Select(_ => {
                var entity = A.Fake<IEntitySlim>();
                A.CallTo(() => entity.Key).Returns(Guid.NewGuid());
                return entity;
            })
            .ToArray();

        long totalRecords;
        A.CallTo(() => _entityService.GetPagedDescendants(
                objectType,
                A<long>._,
                A<int>._,
                out totalRecords,
                A<IQuery<IUmbracoEntity>?>._,
                A<Ordering?>._,
                A<bool>._))
            .ReturnsLazily(call => {
                var pageIndex = call.GetArgument<long>(1);
                var pageSize = call.GetArgument<int>(2);
                return entities.Skip((int)(pageIndex * pageSize)).Take(pageSize);
            })
            .AssignsOutAndRefParameters((long)count);

        return [.. entities.Select(entity => entity.Key)];
    }
}
