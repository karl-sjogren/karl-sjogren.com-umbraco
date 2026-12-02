using Examine.Search;
using Umbraco.Cms.Core.Search.Querying;

using UmbracoSearchResult = Umbraco.Cms.Core.Search.Querying.SearchResult;

namespace UmbracoBlog.Umbraco.Features.Search;

public interface IUmbracoBlogSearcher {
    UmbracoSearchResult SearchWithMinimumShouldMatch(string indexAlias, AccessContext? accessContext, string field, string[] values, int minimumNumberShouldMatch, int skip, int take, Func<IBooleanOperation, IBooleanOperation>? configureQuery = null);
}
