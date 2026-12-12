using Microsoft.AspNetCore.Mvc.ViewComponents;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Search;
using Umbraco.Cms.Core.Search.Querying;
using UmbracoBlog.Umbraco.Features.Elements.Components.BlogPostSeries;

namespace UmbracoBlog.Umbraco.Tests.Features.Elements.Components.BlogPostSeries;

public class BlogPostSeriesViewComponentTests {
    private readonly ISearcher _searcher = A.Fake<ISearcher>();
    private readonly IPublishedContentQuery _publishedContentQuery = A.Fake<IPublishedContentQuery>();
    private readonly IFriendlyPublishedContentHelper _friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();

    [Fact]
    public async Task InvokeAsync_InvalidElement_ThrowsArgumentNullExceptionAsync() {
        // Arrange
        var element = A.Fake<IPublishedElement>();
        var currentPost = CreateBlogPost("Current", DateTime.UnixEpoch, 1);
        var component = CreateComponent();

        // Act
        var action = () => component.InvokeAsync(element, currentPost);

        // Assert
        await action.ShouldThrowAsync<ArgumentNullException>();
    }

    [Fact]
    public async Task InvokeAsync_SearchResults_OrdersPostsAndMarksCurrentAsync() {
        // Arrange
        var element = CreateSeriesElement("Series");
        var currentPost = CreateBlogPost("Current", new DateTime(2026, 6, 1), 2);
        var firstPost = CreateBlogPost("First", new DateTime(2026, 1, 1), 1);

        A.CallTo(() => _publishedContentQuery.Content(firstPost.Key)).Returns(firstPost);
        A.CallTo(() => _publishedContentQuery.Content(firstPost.Id)).Returns(firstPost);
        A.CallTo(() => _publishedContentQuery.Content(currentPost.Key)).Returns(currentPost);
        A.CallTo(() => _publishedContentQuery.Content(currentPost.Id)).Returns(currentPost);
        A.CallTo(() => _friendlyHelper.Url(A<IPublishedContent>._!, A<string?>._, A<UrlMode>._))
            .ReturnsLazily(call => $"https://example.com/{call.GetArgument<IPublishedContent>(0)!.Name}");

        A.CallTo(_searcher)
            .WithReturnType<Task<SearchResult>>()
            .Returns(new SearchResult(
                2,
                [
                    new Document(currentPost.Key, UmbracoObjectTypes.Document),
                    new Document(firstPost.Key, UmbracoObjectTypes.Document)
                ],
                [],
                []));

        var component = CreateComponent();

        // Act
        var result = await component.InvokeAsync(element, currentPost);

        // Assert
        var model = result.ShouldBeOfType<ViewViewComponentResult>()
            .ViewData!.Model.ShouldBeOfType<BlogPostSeriesViewModel>();
        model.Title.ShouldBe("Series");
        model.Parts.Select(part => part.Title).ShouldBe(["First", "Current"]);
        model.Parts.Last().IsCurrentPost.ShouldBeTrue();
        model.Parts.First().IsCurrentPost.ShouldBeFalse();
    }

    private BlogPostSeriesViewComponent CreateComponent() => new(
        _searcher,
        _publishedContentQuery,
        _friendlyHelper,
        NullLogger<BlogPostSeriesViewComponent>.Instance);

    private static Core.Elements.BlogPostSeriesElement CreateSeriesElement(string name) {
        var content = A.Fake<IPublishedElement>();
        A.CallTo(() => content.Name).Returns(name);
        A.CallTo(() => content.Key).Returns(Guid.NewGuid());
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Elements.BlogPostSeriesElement.PropertyAliases.SeriesName))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(name);
        return new Core.Elements.BlogPostSeriesElement(content, A.Fake<IPublishedValueFallback>());
    }

    private static Core.Documents.BlogPost CreateBlogPost(string name, DateTime publishDate, int id) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns(name);
        A.CallTo(() => content.Id).Returns(id);
        A.CallTo(() => content.Key).Returns(Guid.NewGuid());
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.BlogPost.PropertyAliases.PublishDate))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(publishDate);
        return new Core.Documents.BlogPost(content, A.Fake<IPublishedValueFallback>());
    }
}
