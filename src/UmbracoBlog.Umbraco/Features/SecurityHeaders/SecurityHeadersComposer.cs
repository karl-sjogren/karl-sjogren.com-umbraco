using Umbraco.Cms.Core.Composing;
using Umbraco.Cms.Web.Common.ApplicationBuilder;

namespace UmbracoBlog.Umbraco.Features.SecurityHeaders;

public class SecurityHeadersComposer : IComposer {
    public void Compose(IUmbracoBuilder builder) {
        builder.Services.Configure<UmbracoPipelineOptions>(options => {
            options.AddFilter(new UmbracoPipelineFilter(
                "SecurityHeadersMiddleware",
                prePipeline: app => app.UseMiddleware<SecurityHeadersMiddleware>()
            ));
        });
    }
}
