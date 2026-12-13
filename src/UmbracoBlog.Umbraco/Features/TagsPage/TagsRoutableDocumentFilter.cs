using Umbraco.Cms.Web.Common.Routing;

namespace UmbracoBlog.Umbraco.Features.TagsPage;

// Umbraco treats any path with a file extension as a non-document request, which
// breaks tags containing a dot such as "schema.org"
internal sealed class TagsRoutableDocumentFilter : IRoutableDocumentFilter {
    private readonly IRoutableDocumentFilter _inner;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ITagsPageRequestMatcher _tagsPageRequestMatcher;

    public TagsRoutableDocumentFilter(IRoutableDocumentFilter inner, IHttpContextAccessor httpContextAccessor, ITagsPageRequestMatcher tagsPageRequestMatcher) {
        _inner = inner;
        _httpContextAccessor = httpContextAccessor;
        _tagsPageRequestMatcher = tagsPageRequestMatcher;
    }

    // The matcher needs the host for domain resolution, so it reads the current request
    // rather than absPath, which Umbraco always passes as the current request's path
    public bool IsDocumentRequest(string absPath) =>
        _inner.IsDocumentRequest(absPath)
            || (_httpContextAccessor.HttpContext is { } httpContext && _tagsPageRequestMatcher.IsTagDetailsRequest(httpContext.Request));
}
