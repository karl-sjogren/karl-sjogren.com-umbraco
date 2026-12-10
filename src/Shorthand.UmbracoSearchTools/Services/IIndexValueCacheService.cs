namespace Shorthand.UmbracoSearchTools.Services;

public interface IIndexValueCacheService {
    /// <summary>
    /// Removes the cached index values for every item the given index contains.
    /// </summary>
    /// <returns>The number of items processed, or <see langword="null"/> when no content index is registered with the alias.</returns>
    Task<long?> ClearAsync(string indexAlias, CancellationToken cancellationToken);
}
