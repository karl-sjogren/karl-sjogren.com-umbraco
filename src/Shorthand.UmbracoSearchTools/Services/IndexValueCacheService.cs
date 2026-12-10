using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Search.Configuration;
using Umbraco.Cms.Core.Search.Indexing;
using Umbraco.Cms.Core.Services;

namespace Shorthand.UmbracoSearchTools.Services;

/// <summary>
/// The index value cache is not partitioned by index. Its entries are keyed by item key and a published flag, so
/// clearing it for one index means removing the entries for every item of the object types the index contains,
/// using the published or draft variant depending on the index's content change strategy.
/// </summary>
/// <remarks>
/// Another index containing the same object types with the same strategy shares those entries, and loses them too.
/// </remarks>
public class IndexValueCacheService : IIndexValueCacheService {
    // Keeps each delete well below SQL Server's limit of 2100 parameters per statement
    private const int _pageSize = 1000;

    private readonly IIndexDocumentService _indexDocumentService;
    private readonly IEntityService _entityService;
    private readonly IOptions<IndexOptions> _indexOptions;

    public IndexValueCacheService(IIndexDocumentService indexDocumentService, IEntityService entityService, IOptions<IndexOptions> indexOptions) {
        _indexDocumentService = indexDocumentService;
        _entityService = entityService;
        _indexOptions = indexOptions;
    }

    public async Task<long?> ClearAsync(string indexAlias, CancellationToken cancellationToken) {
        var registration = _indexOptions.Value.GetContentIndexRegistration(indexAlias);
        if(registration is null) {
            return null;
        }

        var published = typeof(IPublishedContentChangeStrategy).IsAssignableFrom(registration.ContentChangeStrategy);

        long itemCount = 0;
        foreach(var objectType in registration.ContainedObjectTypes) {
            itemCount += await ClearObjectTypeAsync(objectType, published, cancellationToken);
        }

        return itemCount;
    }

    private async Task<long> ClearObjectTypeAsync(UmbracoObjectTypes objectType, bool published, CancellationToken cancellationToken) {
        long pageIndex = 0;
        long itemCount = 0;
        long totalRecords;

        do {
            cancellationToken.ThrowIfCancellationRequested();

            var keys = _entityService
                .GetPagedDescendants(objectType, pageIndex, _pageSize, out totalRecords)
                .Select(entity => entity.Key)
                .ToArray();

            if(keys.Length == 0) {
                break;
            }

            await _indexDocumentService.DeleteAsync(keys, published, cancellationToken);

            itemCount += keys.Length;
            pageIndex++;
        } while(pageIndex * _pageSize < totalRecords);

        return itemCount;
    }
}
