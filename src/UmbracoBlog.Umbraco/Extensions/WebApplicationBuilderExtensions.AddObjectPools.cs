using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.ObjectPool;

namespace UmbracoBlog.Umbraco.Extensions;

public static partial class WebApplicationBuilderExtensions {
    extension(WebApplicationBuilder builder) {
        public void AddObjectPools() {
            builder.Services.TryAddSingleton<ObjectPoolProvider, DefaultObjectPoolProvider>();

            builder.Services.TryAddKeyedSingleton(InjectedServiceKeys.PictureTagHelperStringBuilderPool, (serviceProvider, _) => {
                var provider = serviceProvider.GetRequiredService<ObjectPoolProvider>();

                var policy = new StringBuilderPooledObjectPolicy();

                return provider.Create(policy);
            });
        }
    }
}
