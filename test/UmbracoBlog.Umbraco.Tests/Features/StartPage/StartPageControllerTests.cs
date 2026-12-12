using Microsoft.AspNetCore.Mvc.ViewEngines;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.StartPage;

namespace UmbracoBlog.Umbraco.Tests.Features.StartPage;

public class StartPageControllerTests {
    private readonly IFriendlyPublishedContentHelper _friendlyPublishedContentHelper = A.Fake<IFriendlyPublishedContentHelper>();

    [Fact]
    public void GetBlogPosts_NoBlogIndex_ReturnsEmptyCollection() {
        // Arrange
        var startPage = CreateStartPage();

        var controller = CreateController();

        // Act
        var posts = controller.GetBlogPosts(startPage, 1, 10, out var totalPosts);

        // Assert
        posts.ShouldBeEmpty();
        totalPosts.ShouldBe(0);
    }

    [Fact]
    public void GetBlogPosts_BlogPosts_OrdersNewestFirstAndPaginates() {
        // Arrange
        var startPage = CreateStartPage();
        var blogIndex = CreateBlogIndex();
        var posts = new[] {
            CreateBlogPost("Oldest", new DateTime(2026, 11, 1)),
            CreateBlogPost("Newest", new DateTime(2026, 12, 1)),
            CreateBlogPost("Middle", new DateTime(2026, 11, 15))
        };

        A.CallTo(() => _friendlyPublishedContentHelper.ChildrenOfType(
                startPage,
                Core.Documents.BlogIndex.ModelTypeAlias,
                A<string?>._))
            .Returns([blogIndex]);
        A.CallTo(() => _friendlyPublishedContentHelper.ChildrenOfType(
                blogIndex,
                Core.Documents.BlogPost.ModelTypeAlias,
                A<string?>._))
            .Returns(posts);

        var controller = CreateController();

        // Act
        var page = controller.GetBlogPosts(startPage, 1, 2, out var totalPosts);

        // Assert
        page.Select(post => post.Name).ShouldBe(["Newest", "Middle"]);
        totalPosts.ShouldBe(3);
    }

    [Fact]
    public void GetBlogPosts_PageOutsideRange_ReturnsEmptyCollectionAndTotalCount() {
        // Arrange
        var startPage = CreateStartPage();
        var blogIndex = CreateBlogIndex();
        var posts = new[] {
            CreateBlogPost("Only post", new DateTime(2026, 12, 1))
        };

        A.CallTo(() => _friendlyPublishedContentHelper.ChildrenOfType(
                startPage,
                Core.Documents.BlogIndex.ModelTypeAlias,
                A<string?>._))
            .Returns([blogIndex]);
        A.CallTo(() => _friendlyPublishedContentHelper.ChildrenOfType(
                blogIndex,
                Core.Documents.BlogPost.ModelTypeAlias,
                A<string?>._))
            .Returns(posts);

        var controller = CreateController();

        // Act
        var page = controller.GetBlogPosts(startPage, 2, 10, out var totalPosts);

        // Assert
        page.ShouldBeEmpty();
        totalPosts.ShouldBe(1);
    }

    private StartPageController CreateController() => new(
        _friendlyPublishedContentHelper,
        A.Fake<ILayoutViewModelFactory>(),
        A.Fake<ICompositeViewEngine>(),
        A.Fake<IUmbracoContextAccessor>(),
        NullLogger<StartPageController>.Instance);

    private static Core.Documents.StartPage CreateStartPage() =>
        new(A.Fake<IPublishedContent>(), A.Fake<IPublishedValueFallback>());

    private static Core.Documents.BlogIndex CreateBlogIndex() =>
        new(A.Fake<IPublishedContent>(), A.Fake<IPublishedValueFallback>());

    private static Core.Documents.BlogPost CreateBlogPost(string name, DateTime publishDate) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns(name);
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => content.GetProperty(Core.Documents.BlogPost.PropertyAliases.PublishDate))
            .Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(publishDate);
        return new Core.Documents.BlogPost(content, A.Fake<IPublishedValueFallback>());
    }
}
