using Umbraco.Cms.Core.Routing;

namespace UmbracoBlog.Umbraco.Features.TagsPage;

internal static class TagsPagePath {
    // Splits "/tags/schema.org" into the route of the potential tags page ("/tags") and the tag ("schema.org")
    public static bool TrySplit(string absolutePath, DomainAndUri? domain, [NotNullWhen(true)] out string? parentPath, [NotNullWhen(true)] out string? tag) {
        parentPath = null;
        tag = null;

        var path = domain is null
            ? absolutePath
            : DomainUtilities.PathRelativeToDomain(domain.Uri, absolutePath);

        path = path.TrimEnd('/');
        var lastSlash = path.LastIndexOf('/', StringComparison.Ordinal);
        if(lastSlash < 0) {
            return false;
        }

        parentPath = lastSlash == 0 ? "/" : path[..lastSlash];
        tag = path[(lastSlash + 1)..];
        return true;
    }
}
