using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Services;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.NotFoundPage;

namespace UmbracoBlog.Umbraco.Tests.Features.NotFoundPage;

public class NotFoundPageContentFinderTests {
    private readonly ISiteSettingsHelper _siteSettingsHelper = A.Fake<ISiteSettingsHelper>();
    private int _siteSettingsHelperResolveCount;

    [Fact]
    public async Task TryFindContent_NotFoundPageConfigured_SetsContentAndStatusAsync() {
        // Arrange
        var notFoundPage = CreateNotFoundPage();
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(CreateSiteSettings(notFoundPage));

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeTrue();
        request.PublishedContent.ShouldBeSameAs(notFoundPage);
        request.ResponseStatusCode.ShouldBe(404);
    }

    [Fact]
    public async Task TryFindContent_NoSiteSettings_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(null);

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_SiteSettingsWithoutNotFoundPage_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(CreateSiteSettings(null));

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_PickedPageIsNotNotFoundPage_DoesNotHandleRequestAsync() {
        // Arrange
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(CreateSiteSettings(A.Fake<IPublishedContent>()));

        var request = CreateRequest();
        var finder = CreateFinder();

        // Act
        var found = await finder.TryFindContent(request);

        // Assert
        found.ShouldBeFalse();
        request.PublishedContent.ShouldBeNull();
    }

    [Fact]
    public async Task TryFindContent_MultipleRequests_ResolvesHelperFromNewScopeEachTimeAsync() {
        // Arrange
        A.CallTo(() => _siteSettingsHelper.GetSiteSettings()).Returns(null);

        var finder = CreateFinder();

        // Act
        await finder.TryFindContent(CreateRequest());
        await finder.TryFindContent(CreateRequest());

        // Assert
        _siteSettingsHelperResolveCount.ShouldBe(2);
    }

    private NotFoundPageContentFinder CreateFinder() {
        var services = new ServiceCollection();
        services.AddScoped(_ => {
            _siteSettingsHelperResolveCount++;
            return _siteSettingsHelper;
        });

        var serviceProvider = services.BuildServiceProvider(new ServiceProviderOptions { ValidateScopes = true });

        return new NotFoundPageContentFinder(
            serviceProvider.GetRequiredService<IServiceScopeFactory>(),
            NullLogger<NotFoundPageContentFinder>.Instance);
    }

    private static Core.Elements.SiteSettingsElement CreateSiteSettings(IPublishedContent? notFoundPage) {
        var element = A.Fake<IPublishedElement>();
        if(notFoundPage is not null) {
            SetupProperty(element, Core.Elements.SiteSettingsElement.PropertyAliases.NotFoundPage, notFoundPage);
        }

        return new Core.Elements.SiteSettingsElement(element, A.Fake<IPublishedValueFallback>());
    }

    private static Core.Documents.NotFoundPage CreateNotFoundPage() =>
        new(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());

    private static void SetupProperty(IPublishedElement element, string alias, object value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => element.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }

    private static PublishedRequestBuilder CreateRequest() =>
        new(new Uri("https://example.com/missing-page"), A.Fake<ITemplateService>());
}
