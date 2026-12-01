using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.Search.Indexing;
using Umbraco.Cms.Search.Provider.Examine.Configuration;
using Umbraco.Cms.Search.Provider.Examine.Services;

namespace UmbracoBlog.Umbraco.Features.Search;

public class SearchComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        builder.Services.AddSingleton<IContentIndexer, ContentTypeAliasContentIndexer>();
        builder.Services.AddSingleton<IContentIndexer, PartOfSeriesContentIndexer>();

        builder.Services.AddTransient<IExamineSearcher, UmbracoBlogSearcher>();
        builder.Services.AddTransient<IUmbracoBlogSearcher, UmbracoBlogSearcher>();

        // Uncomment this to clear that nasty cache that prevents us from doing stuff easily
        //builder.Services.AddHostedService<CleanSearchCachesBackgroundService>();

        builder.Services.Configure<FieldOptions>(options => options.Fields = [
            new() { PropertyName = Core.Documents.BlogPost.PropertyAliases.Tags, FieldValues = FieldValues.Keywords, Facetable = true },
        ]);
    }
}
