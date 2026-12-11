using Microsoft.AspNetCore.Mvc.ViewEngines;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.BlogPost;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogPost;

public class BlogPostControllerTests {
    [Fact]
    public void GetSimilarPostViewModels_SimilarPosts_MapsTitleDateAndUrl() {
        // Arrange
        var currentPost = CreateBlogPost("Current", DateTime.UnixEpoch);
        var similarPost = CreateBlogPost("Related", new DateTime(2026, 12, 1));

        var similarService = A.Fake<IBlogPostSimilarPostsService>();
        A.CallTo(() => similarService.GetSimilarPosts(currentPost, 6, 2))
            .Returns([similarPost]);
        A.CallTo(() => similarService.GetSimilarPosts(currentPost, 6, 1))
            .Returns([]);

        var friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();
        A.CallTo(() => friendlyHelper.Url(similarPost, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/related");

        var controller = new BlogPostController(
            similarService,
            friendlyHelper,
            A.Fake<ILayoutViewModelFactory>(),
            A.Fake<ICompositeViewEngine>(),
            A.Fake<IUmbracoContextAccessor>(),
            NullLogger<BlogPostController>.Instance);

        // Act
        var results = controller.GetSimilarPostViewModels(currentPost);

        // Assert
        results.ShouldHaveSingleItem().ShouldBe(new BlogPostSimilarPostViewModel(
            "Related",
            new DateTime(2026, 12, 1),
            "https://example.com/related"));
    }

    [Fact]
    public void GetSimilarPostViewModels_SimilarPosts_TriesToGetAdditionalPosts() {
        // Arrange
        var currentPost = CreateBlogPost("Current", DateTime.UnixEpoch);
        var similarPost = CreateBlogPost("Related", new DateTime(2026, 12, 1));
        var additionalPost = CreateBlogPost("Additional", new DateTime(2026, 12, 2));

        var similarService = A.Fake<IBlogPostSimilarPostsService>();
        A.CallTo(() => similarService.GetSimilarPosts(currentPost, 6, 2))
            .Returns([similarPost]);
        A.CallTo(() => similarService.GetSimilarPosts(currentPost, 6, 1))
            .Returns([additionalPost]);

        var friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();
        A.CallTo(() => friendlyHelper.Url(similarPost, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/related");
        A.CallTo(() => friendlyHelper.Url(additionalPost, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/additional");

        var controller = new BlogPostController(
            similarService,
            friendlyHelper,
            A.Fake<ILayoutViewModelFactory>(),
            A.Fake<ICompositeViewEngine>(),
            A.Fake<IUmbracoContextAccessor>(),
            NullLogger<BlogPostController>.Instance);

        // Act
        var results = controller.GetSimilarPostViewModels(currentPost);

        // Assert
        results.ShouldContain(new BlogPostSimilarPostViewModel(
            "Related",
            new DateTime(2026, 12, 1),
            "https://example.com/related"));
        results.ShouldContain(new BlogPostSimilarPostViewModel(
            "Additional",
            new DateTime(2026, 12, 2),
            "https://example.com/additional"));
    }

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
