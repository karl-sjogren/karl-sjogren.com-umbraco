using Asp.Versioning;
using Examine;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shorthand.UmbracoSearchTools.Models;
using Umbraco.Cms.Search.Provider.Examine.Services;

namespace Shorthand.UmbracoSearchTools.Controllers;

[ApiVersion("1.0")]
[ApiExplorerSettings(GroupName = "Index fields")]
public class IndexFieldsController : SearchToolsApiControllerBase {
    private readonly IExamineManager _examineManager;
    private readonly IActiveIndexManager _activeIndexManager;

    public IndexFieldsController(IExamineManager examineManager, IActiveIndexManager activeIndexManager) {
        _examineManager = examineManager;
        _activeIndexManager = activeIndexManager;
    }

    /// <summary>
    /// Lists the Lucene field names present in an Examine backed index.
    /// </summary>
    [HttpGet("indexes/{indexAlias}/fields")]
    [ProducesResponseType<IReadOnlyCollection<IndexFieldResponseModel>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetFields(string indexAlias) {
        // With zero downtime indexing enabled the alias maps to one of two physical indexes.
        var activeIndexName = _activeIndexManager.ResolveActiveIndexName(indexAlias);

        if(!_examineManager.TryGetIndex(activeIndexName, out var index) || index is not IIndexStats stats) {
            return NotFound();
        }

        var fields = stats
            .GetFieldNames()
            .Order(StringComparer.Ordinal)
            .Select(name => new IndexFieldResponseModel(
                name,
                index.FieldDefinitions.TryGetValue(name, out var definition) ? definition.Type : null))
            .ToList();

        return Ok(fields);
    }
}
