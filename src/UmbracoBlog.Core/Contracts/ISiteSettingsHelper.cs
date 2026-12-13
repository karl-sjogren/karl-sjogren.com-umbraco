using UmbracoBlog.Core.Elements;

namespace UmbracoBlog.Core.Contracts;

public interface ISiteSettingsHelper {
    /// <summary>
    /// Gets the site settings element from the start pages.
    /// </summary>
    /// <returns>The site settings element if it exists; otherwise, null.</returns>
    SiteSettingsElement? GetSiteSettings();
}
