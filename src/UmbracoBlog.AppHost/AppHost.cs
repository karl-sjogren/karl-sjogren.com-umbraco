using UmbracoBlog.AppHost.Extensions;

var builder = DistributedApplication.CreateBuilder(args);

var umbraco = builder.AddUmbracoProject("umbraco-blog");

builder
    .AddSqlServer(umbraco, "umbraco-blog-sql", "umbraco-blog-sqldb")
    .AddAzureStorage(umbraco, "umbraco-blog-storage", "umbraco-blog-media")
    .AddRedisCache(umbraco, "umbraco-blog-redis")
    .AddFrontendProject()
    .AddBackofficeExtension(umbraco)
    .AddAnalyticsClient(umbraco);

builder.Build().Run();
