using Aspire.Hosting.Dotnet;

namespace UmbracoBlog.AppHost.Extensions;

internal static partial class IDistributedApplicationBuilderExtensions {
    public static IDistributedApplicationBuilder AddSearchToolsExtension(
            this IDistributedApplicationBuilder builder,
            IResourceBuilder<DotnetProjectResource> umbracoProject) {
        if(!builder.ExecutionContext.IsRunMode) {
            return builder;
        }

        var searchTools = builder
            .AddJavaScriptApp("shorthand-umbraco-search-tools", "../Shorthand.UmbracoSearchTools/Client", runScriptName: "watch")
            .WithYarn();

        umbracoProject
            .WaitFor(searchTools);

        return builder;
    }
}
