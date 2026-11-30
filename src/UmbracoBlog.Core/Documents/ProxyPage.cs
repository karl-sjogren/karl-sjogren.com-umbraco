using Shorthand.UmbracoCodeFirst;
using Shorthand.UmbracoCodeFirst.Attributes;
using UmbracoBlog.Core.DataTypes;

namespace UmbracoBlog.Core.Documents;

[UCFDocument(
    "Proxy Page",
    Icon = UmbracoIcons.Link,
    AllowAsRoot = false)]
public partial class ProxyPage {
    [UCFProperty(
        "Proxy to",
        UmbracoBlogTextDataType.Alias,
        SortOrder = 0,
        Mandatory = true)]
    [UCFDescription("The url to proxy to.")]
    public partial string ProxyTo { get; }
}
