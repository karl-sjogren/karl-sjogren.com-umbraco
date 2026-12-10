using Microsoft.Extensions.DependencyInjection;
using Shorthand.UmbracoSearchTools.Services;
using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Core.DependencyInjection;

namespace Shorthand.UmbracoSearchTools.Composers;

public class SearchToolsServicesComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) =>
        builder.Services.AddTransient<IIndexValueCacheService, IndexValueCacheService>();
}
