namespace Shorthand.UmbracoSearchTools.Models;

/// <summary>
/// The result of clearing the index value cache for one index.
/// </summary>
/// <param name="ItemCount">The number of items in the index whose cached values were removed.</param>
public record ClearIndexValueCacheResponseModel(long ItemCount);
