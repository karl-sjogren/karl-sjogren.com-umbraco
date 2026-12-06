using Umbraco.Cms.Core.Composing;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.StartPage;

public class StartPageComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        builder.Services.AddScoped<ICanonicalUrlProvider, StartPageCanonicalUrlProvider>();
    }
}
