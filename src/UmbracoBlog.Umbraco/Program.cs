using RobotsTxt;
using Shorthand.Vite;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.Helpers;
using UmbracoBlog.Core.Services;
using UmbracoBlog.Umbraco.Extensions;

var builder = WebApplication.CreateBuilder(args);

#if DEBUG
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
#endif

builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddComposers()
    .ConfigureAspireServices(builder)
    .Build();

builder.AddServiceDefaults();
builder.AddImageSharpWeb();
builder.AddObjectPools();
builder.AddRobotsTxt();

builder.WebHost.ConfigureKestrel(options => options.AddServerHeader = false);

builder.Services.AddMvc().AddFeatureFolders();

builder.Services.AddVite(options => {
    options.ManifestFileName = ".vite/manifest.json";
    options.Port = 5010;
    options.Https = true;
});

builder.Services.AddScoped<ICanonicalUrlGenerator, CanonicalUrlGenerator>();
builder.Services.AddScoped<IElementHelper, ElementHelper>();
builder.Services.AddScoped<IImageHelper, ImageHelper>();
builder.Services.AddScoped<IImageUrlService, ImageUrlService>();
builder.Services.AddScoped<ILayoutViewModelFactory, LayoutViewModelFactory>();
builder.Services.AddScoped<IReadingTimeCalculator, ReadingTimeCalculator>();
builder.Services.AddScoped<ISiteSettingsHelper, SiteSettingsHelper>();

builder.Services.Configure<StaticFileOptions>(options => {
    var cachePeriod = TimeSpan.FromDays(90);
    var cachablePaths = new[] { "/static/", "/assets/" };

    options.OnPrepareResponse = ctx => {
        if(cachablePaths.Any(path => ctx.Context.Request.Path.Value?.Contains(path, StringComparison.OrdinalIgnoreCase) == true)) {
            ctx.Context.Response.Headers.CacheControl = $"public,max-age={cachePeriod.TotalSeconds}";
        }
    };
});

var app = builder.Build();

await app.BootUmbracoAsync();

if(!app.Environment.IsDevelopment()) {
    app.UseHsts();
    app.UseHttpsRedirection();
}

if(app.Environment.IsDevelopment()) {
    //app.UseExceptionHandler("/error");
    app.UseDeveloperExceptionPage();
} else {
    app.UseExceptionHandler("/error");
}

app.UseRobotsTxt();

app.UseUmbraco()
    .WithMiddleware(u => {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u => {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();
