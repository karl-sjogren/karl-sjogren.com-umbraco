using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shorthand.UmbracoSearchTools.Models;
using Shorthand.UmbracoSearchTools.Services;

namespace Shorthand.UmbracoSearchTools.Controllers;

[ApiVersion("1.0")]
[ApiExplorerSettings(GroupName = "Index value cache")]
public class IndexValueCacheController : SearchToolsApiControllerBase {
    private readonly IIndexValueCacheService _indexValueCacheService;
    private readonly ILogger<IndexValueCacheController> _logger;

    public IndexValueCacheController(IIndexValueCacheService indexValueCacheService, ILogger<IndexValueCacheController> logger) {
        _indexValueCacheService = indexValueCacheService;
        _logger = logger;
    }

    /// <summary>
    /// Removes the cached index values for the items an index contains. The index has to be rebuilt afterwards
    /// for content indexers and property value handlers to run again.
    /// </summary>
    [HttpDelete("indexes/{indexAlias}/value-cache")]
    [ProducesResponseType<ClearIndexValueCacheResponseModel>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ClearIndexValueCacheAsync(string indexAlias, CancellationToken cancellationToken) {
        _logger.LogInformation("Clearing the index value cache for {IndexAlias}, requested by {UserName}.", indexAlias, User.Identity?.Name);

        var itemCount = await _indexValueCacheService.ClearAsync(indexAlias, cancellationToken);
        if(itemCount is null) {
            return NotFound();
        }

        _logger.LogInformation("Cleared the index value cache for {IndexAlias} ({ItemCount} items).", indexAlias, itemCount);
        return Ok(new ClearIndexValueCacheResponseModel(itemCount.Value));
    }
}
