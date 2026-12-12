using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Umbraco.Cms.Core.Search.Indexing;
using Umbraco.Cms.Search.Provider.Examine.Configuration;
using Umbraco.Cms.Search.Provider.Examine.Services;
using UmbracoBlog.Umbraco.Features.Search;

namespace UmbracoBlog.Umbraco.Tests.Features.Search;

public class SearchComposerTests {
    [Fact]
    public void Compose_RegistersIndexersAndSearchers_WithExpectedLifetimes() {
        // Arrange
        var services = new ServiceCollection();
        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        var composer = new SearchComposer();

        // Act
        composer.Compose(builder);

        // Assert
        services
            .Where(descriptor => descriptor.ServiceType == typeof(IContentIndexer))
            .Select(descriptor => (descriptor.ImplementationType, descriptor.Lifetime))
            .ShouldContain((typeof(ContentTypeAliasContentIndexer), ServiceLifetime.Singleton));
        services
            .Where(descriptor => descriptor.ServiceType == typeof(IContentIndexer))
            .Select(descriptor => (descriptor.ImplementationType, descriptor.Lifetime))
            .ShouldContain((typeof(PartOfSeriesContentIndexer), ServiceLifetime.Singleton));
        services
            .Single(descriptor => descriptor.ServiceType == typeof(IExamineSearcher))
            .ImplementationType
            .ShouldBe(typeof(UmbracoBlogSearcher));
        services
            .Single(descriptor => descriptor.ServiceType == typeof(IUmbracoBlogSearcher))
            .ImplementationType
            .ShouldBe(typeof(UmbracoBlogSearcher));
    }

    [Fact]
    public void Compose_ConfiguresTagFieldAsFacetableKeyword() {
        // Arrange
        var services = new ServiceCollection();
        var builder = A.Fake<IUmbracoBuilder>();
        A.CallTo(() => builder.Services).Returns(services);

        var composer = new SearchComposer();

        // Act
        composer.Compose(builder);

        // Assert
        using var provider = services.BuildServiceProvider();
        var options = provider.GetRequiredService<IOptions<FieldOptions>>().Value;
        var field = options.Fields.ShouldHaveSingleItem();
        field.PropertyName.ShouldBe(Core.Documents.BlogPost.PropertyAliases.Tags);
        field.FieldValues.ShouldBe(FieldValues.Keywords);
        field.Facetable.ShouldBeTrue();
    }
}
