using Umbraco.Cms.Core.Composing;

namespace UmbracoBlog.Umbraco.Features.NotFoundPage;

public class NotFoundPageComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        builder.SetContentLastChanceFinder<NotFoundPageContentFinder>();
    }
}
