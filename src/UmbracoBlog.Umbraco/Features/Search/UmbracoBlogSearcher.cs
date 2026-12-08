using Examine;
using Examine.Lucene.Search;
using Examine.Search;
using Lucene.Net.Index;
using Lucene.Net.Search;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Search.Querying;
using Umbraco.Cms.Search.Provider.Examine.Configuration;
using Umbraco.Cms.Search.Provider.Examine.Helpers;
using Umbraco.Cms.Search.Provider.Examine.Services;

using Filter = global::Umbraco.Cms.Core.Search.Querying.Filtering.Filter;

namespace UmbracoBlog.Umbraco.Features.Search;

public class UmbracoBlogSearcher : NewExamineSearcher, IUmbracoBlogSearcher {
    private readonly ILogger<UmbracoBlogSearcher> _logger;

    public UmbracoBlogSearcher(
            IExamineManager examineManager,
            IOptions<SearcherOptions> searcherOptions,
            IActiveIndexManager activeIndexManager,
            ILogger<UmbracoBlogSearcher> logger)
            : base(examineManager, searcherOptions, activeIndexManager) {
        _logger = logger;
    }

    // Added filters argument here, which of course doesn't exist
    protected override IBooleanOperation CreateBaseQuery(IIndex index, string? query, string? culture, string? segment, AccessContext? accessContext, IEnumerable<Filter>? filters) {
        var minimumShouldMatchFilter = filters?.OfType<MinimumShouldMatchFilter>().FirstOrDefault();
        if(minimumShouldMatchFilter is null) {
            return base.CreateBaseQuery(index, query, culture, segment, accessContext);
        }

        var luceneQuery = (LuceneSearchQuery)index.Searcher
            .CreateQuery();

        var keywordField = FieldNameHelper.FieldName(minimumShouldMatchFilter.FieldName, "keywords");
        var filterTerms = minimumShouldMatchFilter.Values.Select(value => new Term(keywordField, value)).ToArray();

        var minMatchBooleanQuery = new BooleanQuery() {
            MinimumNumberShouldMatch = minimumShouldMatchFilter.MinimumNumberShouldMatch
        };

        foreach(var term in filterTerms) {
            minMatchBooleanQuery.Add(new TermQuery(term), Occur.SHOULD);
        }

        var searchQuery = luceneQuery
            .LuceneQuery(minMatchBooleanQuery, BooleanOperation.And)
            .And()
            .GroupedOr([Constants.SystemFields.Culture], string.IsNullOrEmpty(culture) ? [Constants.Variance.Invariant] : [culture, Constants.Variance.Invariant]);

        if(query is not null) {
            // when performing wildcard search on phrase queries, the results can be somewhat surprising. for example:
            // 1. wildcard search for "something whatever" yields all documents with either "something" or "whatever".
            // 2. wildcard searching for "some what" does not yield documents with "something", but it does yield
            //    documents with "whatever" because the wildcard is applied at the end of the query.
            // to counter for these cases, we split the query into multiple terms and apply wildcard search to each
            // term with AND grouping.
            var terms = query.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            foreach(var term in terms) {
                searchQuery.And().Group(nestedQuery => CreateAggregatedTextQuery(nestedQuery, term, segment));
            }
        }

        AddProtection(searchQuery, accessContext);

        return searchQuery;
    }

    protected override void AddCustomFilter(IBooleanOperation searchQuery, Filter filter, string? culture, string? segment) {
        // Not doing anything with MinimumShouldMatchFilter here since we can't add a Lucene-specific query in this context.
    }
}

public record MinimumShouldMatchFilter(string FieldName, string[] Values, int MinimumNumberShouldMatch, bool Negate)
    : Filter(FieldName, Negate) {
}
