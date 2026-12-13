
using Aspire.Hosting.Dotnet;

namespace UmbracoBlog.AppHost.Extensions;

internal static partial class IDistributedApplicationBuilderExtensions {
    public static IDistributedApplicationBuilder AddAnalyticsClient(
            this IDistributedApplicationBuilder builder,
            IResourceBuilder<DotnetProjectResource> umbracoProject) {
        if(!builder.ExecutionContext.IsRunMode) {
            return builder;
        }

        var analyticsClient = builder
            .AddJavaScriptApp("shorthand-umbraco-analytics", "../Shorthand.UmbracoAnalytics/Client", runScriptName: "watch")
            .WithYarn();

        umbracoProject
            .WaitFor(analyticsClient);

        return builder;
    }
}
