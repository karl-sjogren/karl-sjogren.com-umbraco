using Yarp.ReverseProxy.Configuration;
using Yarp.ReverseProxy.Transforms;

namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public static class RouteConfigExtensions {
    extension(RouteConfig route) {
        public RouteConfig WithTransformRedirect(string location, bool permanent) {
            ArgumentNullException.ThrowIfNull(location);

            if(string.IsNullOrWhiteSpace(location)) {
                throw new InvalidOperationException("location must be at lease 1 character.");
            }

            return route.WithTransform(transform => {
                transform[RedirectRequestTransform.RedirectKey] = location;
                transform[RedirectRequestTransform.PermanentKey] = permanent.ToString();
            });
        }
    }
}
