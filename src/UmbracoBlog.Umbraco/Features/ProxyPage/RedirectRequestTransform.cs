using Yarp.ReverseProxy.Transforms;

namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public class RedirectRequestTransform(string location, bool permanent) : RequestTransform {
    public const string RedirectKey = "redirect";
    public const string PermanentKey = "permanent";

    public override ValueTask ApplyAsync(RequestTransformContext context) {
        context.HttpContext.Response.Redirect(location, permanent);
        return default;
    }
}
