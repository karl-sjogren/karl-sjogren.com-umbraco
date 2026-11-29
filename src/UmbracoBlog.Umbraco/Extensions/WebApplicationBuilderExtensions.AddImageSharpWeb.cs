using Microsoft.Net.Http.Headers;
using SixLabors.ImageSharp.Web.DependencyInjection;
using SixLabors.ImageSharp.Web.Processors;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Web.Providers;
using SixLabors.ImageSharp.Web.Caching;

namespace UmbracoBlog.Umbraco.Extensions;

public static partial class WebApplicationBuilderExtensions {
    extension(WebApplicationBuilder builder) {
        public void AddImageSharpWeb() {
            builder.Services
                .AddImageSharp(options => {
                    static Task onPrepareResponse(HttpContext ctx) {
                        var requestPath = ctx.Request.Path;

                        var cacheDuration = TimeSpan.FromDays(365).TotalSeconds;
                        ctx.Response.Headers[HeaderNames.CacheControl] = "public,must-revalidate,max-age=" + cacheDuration + ",immutable";
                        return Task.CompletedTask;
                    }

                    options.OnPrepareResponseAsync = onPrepareResponse;

                    options.OnParseCommandsAsync = imageCommand => {
                        if(imageCommand.Commands.Count == 0) {
                            return Task.CompletedTask;
                        }

                        // Default to disabling upscaling of images
                        var hasSpecifiedResizeMode = imageCommand.Commands.Contains(ResizeWebProcessor.Mode);
                        if(!hasSpecifiedResizeMode) {
                            imageCommand.Commands.Add(ResizeWebProcessor.Mode, nameof(ResizeMode.Min));
                        }

                        imageCommand.Commands.Add(ResizeWebProcessor.Sampler, "80");

                        return Task.CompletedTask;
                    };
                })
                .RemoveProcessor<AutoOrientWebProcessor>()
                .AddProvider<PhysicalFileSystemProvider>()
                .SetCache<PhysicalFileSystemCache>();
        }
    }
}
