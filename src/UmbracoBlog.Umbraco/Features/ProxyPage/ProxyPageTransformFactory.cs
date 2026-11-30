using Yarp.ReverseProxy.Transforms.Builder;

namespace UmbracoBlog.Umbraco.Features.ProxyPage;

public class ProxyPageTransformFactory : ITransformFactory {
    public bool Validate(TransformRouteValidationContext context, IReadOnlyDictionary<string, string> transformValues) {
        if(transformValues.TryGetValue(RedirectRequestTransform.RedirectKey, out var location) &&
            transformValues.TryGetValue(RedirectRequestTransform.PermanentKey, out var permanentString)) {
            if(string.IsNullOrWhiteSpace(location)) {
                context.Errors.Add(new ArgumentException("a non-empty redirect value (location) is required."));
            }

            if(!bool.TryParse(permanentString, out _)) {
                context.Errors.Add(new ArgumentException("permanent must be a valid bool"));
            }

            return true;
        }

        return false;
    }

    public bool Build(TransformBuilderContext context, IReadOnlyDictionary<string, string> transformValues) {
        if(transformValues.TryGetValue(RedirectRequestTransform.RedirectKey, out var location) &&
            transformValues.TryGetValue(RedirectRequestTransform.PermanentKey, out var permanentString)) {
            if(string.IsNullOrWhiteSpace(location)) {
                throw new ArgumentException("a non-empty redirect value (location) is required.");
            }

            if(!bool.TryParse(permanentString, out var permanent)) {
                throw new ArgumentException("permanent must be a valid bool");
            }

            context.RequestTransforms.Add(new RedirectRequestTransform(location, permanent));
            return true;
        }

        return false;
    }
}
