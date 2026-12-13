using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Shorthand.UmbracoAnalytics.Data;
using Umbraco.Cms.Core.DependencyInjection;
using Umbraco.Cms.Core.Events;
using Umbraco.Cms.Core.Notifications;

namespace Shorthand.UmbracoAnalytics.Tests;

public class UmbracoAnalyticsComposerTests {
    [Fact]
    public void Compose_Always_RegistersDatabaseServices() {
        // Arrange
        var services = new ServiceCollection();

        // Act
        Compose(services, []);

        // Assert
        var executor = services.Single(x => x.ServiceType == typeof(IAnalyticsDbContextExecutor));
        executor.ImplementationType.ShouldBe(typeof(UmbracoAnalyticsDbContextExecutor));
        executor.Lifetime.ShouldBe(ServiceLifetime.Singleton);

        services.ShouldContain(x => x.ServiceType == typeof(AnalyticsDbContext));
        services.ShouldContain(x =>
            x.ServiceType == typeof(INotificationAsyncHandler<UmbracoApplicationStartingNotification>)
            && x.ImplementationType == typeof(MigrateAnalyticsDatabaseHandler));
    }

    [Fact]
    public void Compose_ConfigurationSection_BindsOptions() {
        // Arrange
        var services = new ServiceCollection();
        var configuration = new Dictionary<string, string?> {
            ["UmbracoAnalytics:TimeZone"] = "Europe/Stockholm",
            ["UmbracoAnalytics:EndpointBasePath"] = "/_stats",
            ["UmbracoAnalytics:ClientIpHeaders:0"] = "X-Real-IP",
            ["UmbracoAnalytics:RetentionDays"] = "400"
        };

        // Act
        Compose(services, configuration);

        // Assert
        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<UmbracoAnalyticsOptions>>().Value;
        options.TimeZone.ShouldBe("Europe/Stockholm");
        options.EndpointBasePath.ShouldBe("/_stats");
        options.RetentionDays.ShouldBe(400);
        options.GetClientIpHeaders().ShouldBe(["X-Real-IP"]);
    }

    [Fact]
    public void Compose_NoClientIpHeadersConfigured_UsesDefaults() {
        // Arrange
        var services = new ServiceCollection();

        // Act
        Compose(services, []);

        // Assert
        using var serviceProvider = services.BuildServiceProvider();
        var options = serviceProvider.GetRequiredService<IOptions<UmbracoAnalyticsOptions>>().Value;
        options.GetClientIpHeaders().ShouldBe(["CF-Connecting-IP", "X-Forwarded-For"]);
    }

    [Fact]
    public void Compose_InvalidConfiguration_FailsValidation() {
        // Arrange
        var services = new ServiceCollection();

        // Act
        Compose(services, new Dictionary<string, string?> { ["UmbracoAnalytics:TimeZone"] = "Middle/Earth" });

        // Assert
        using var serviceProvider = services.BuildServiceProvider();
        Should.Throw<OptionsValidationException>(() => serviceProvider.GetRequiredService<IOptions<UmbracoAnalyticsOptions>>().Value);
    }

    private static void Compose(ServiceCollection services, Dictionary<string, string?> configuration) {
        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);
        A.CallTo(() => builder.Config).Returns(new ConfigurationBuilder().AddInMemoryCollection(configuration).Build());

        new UmbracoAnalyticsComposer().Compose(builder);
    }
}
