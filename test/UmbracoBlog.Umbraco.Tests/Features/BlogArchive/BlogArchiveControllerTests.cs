using Microsoft.AspNetCore.Mvc.ViewEngines;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.BlogArchive;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogArchive;

public class BlogArchiveControllerTests {
    private readonly IFriendlyPublishedContentHelper _friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();

    [Fact]
    public void GetBlogArchiveViewModel_NoStartPage_ReturnsEmptyGroups() {
        // Arrange
        var archive = CreateArchive();
        var controller = CreateController();

        // Act
        var viewModel = controller.GetBlogArchiveViewModel(archive);

        // Assert
        viewModel.Content.ShouldBeSameAs(archive);
        viewModel.BlogPosts.ShouldBeEmpty();
    }

    [Fact]
    public void GetBlogArchiveViewModel_Posts_GroupsByYearAndOrdersDescending() {
        // Arrange
        var archive = CreateArchive();
        var startPage = CreateStartPage();
        var blogIndex = CreateBlogIndex();
        var oldPost = CreateBlogPost("Old", new DateTime(2025, 5, 1));
        var newest = CreateBlogPost("Newest", new DateTime(2026, 12, 1));
        var middle = CreateBlogPost("Middle", new DateTime(2026, 6, 1));

        A.CallTo(() => _friendlyHelper.AncestorsOrSelf(archive))
            .Returns([startPage]);
        A.CallTo(() => _friendlyHelper.ChildrenOfType(
                startPage,
                Core.Documents.BlogIndex.ModelTypeAlias,
                A<string?>._))
            .Returns([blogIndex]);
        A.CallTo(() => _friendlyHelper.ChildrenOfType(
                blogIndex,
                Core.Documents.BlogPost.ModelTypeAlias,
                A<string?>._))
            .Returns([oldPost, newest, middle]);
        A.CallTo(() => _friendlyHelper.Url(A<IPublishedContent>._, A<string?>._, A<UrlMode>._))
            .ReturnsLazily(call => $"https://example.com/{call.GetArgument<IPublishedContent>(0)!.Name}");

        var controller = CreateController();

        // Act
        var viewModel = controller.GetBlogArchiveViewModel(archive);

        // Assert
        viewModel.BlogPosts.Select(group => group.Year).ShouldBe([2026, 2025]);
        viewModel.BlogPosts.First().BlogPosts.Select(post => post.Title).ShouldBe(["Newest", "Middle"]);
        viewModel.BlogPosts.Last().BlogPosts.Select(post => post.Title).ShouldBe(["Old"]);
    }

    [Fact]
    public void GetBlogPosts_NoBlogIndex_ReturnsEmptyCollection() {
        // Arrange
        var startPage = CreateStartPage();
        var controller = CreateController();

        // Act
        var posts = controller.GetBlogPosts(startPage);

        // Assert
        posts.ShouldBeEmpty();
    }

    private BlogArchiveController CreateController() => new(
        _friendlyHelper,
        A.Fake<ILayoutViewModelFactory>(),
        A.Fake<ICompositeViewEngine>(),
        A.Fake<IUmbracoContextAccessor>(),
        NullLogger<BlogArchiveController>.Instance);

    private static Core.Documents.BlogArchive CreateArchive() =>
        new(A.Fake<IPublishedContent>(), A.Fake<IPublishedValueFallback>());

    private static Core.Documents.StartPage CreateStartPage() =>
        new(A.Fake<IPublishedContent>(), A.Fake<IPublishedValueFallback>());

    private static Core.Documents.BlogIndex CreateBlogIndex() =>
        new(A.Fake<IPublishedContent>(), A.Fake<IPublishedValueFallback>());

    private static Core.Documents.BlogPost CreateBlogPost(string name, DateTime publishDate) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns(name);
        var headingProperty = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.BlogPost.PropertyAliases.MainHeading))
            .Returns(headingProperty);
        A.CallTo(() => headingProperty.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => headingProperty.GetValue(A<string?>._, A<string?>._)).Returns(name);
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.BlogPost.PropertyAliases.PublishDate))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(publishDate);
        return new Core.Documents.BlogPost(content, A.Fake<IPublishedValueFallback>());
    }
}
