namespace UmbracoBlog.Umbraco.Features.TagsPage;

public interface ITagsPageRequestMatcher {
    bool IsTagDetailsRequest(HttpRequest request);
}
