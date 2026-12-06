using Umbraco.Cms.Core.Composing;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.SearchPage;

public class SearchPageComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        builder.Services.AddScoped<ICanonicalUrlProvider, SearchPageCanonicalUrlProvider>();
    }
}
