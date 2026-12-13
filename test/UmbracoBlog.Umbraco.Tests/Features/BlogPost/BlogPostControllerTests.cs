using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Models.Blocks;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Routing;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Routing;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Umbraco.Features.BlogPost;

namespace UmbracoBlog.Umbraco.Tests.Features.BlogPost;

public class BlogPostControllerTests {
    [Fact]
    public void Index_BlogPost_PassesReadingTimeToViewModel() {
        // Arrange
        var mainContent = new BlockListModel([]);
        var blogPost = CreateBlogPost("Current", DateTime.UnixEpoch, mainContent);

        var readingTimeCalculator = A.Fake<IReadingTimeCalculator>();
        A.CallTo(() => readingTimeCalculator.Calculate(mainContent))
            .Returns(TimeSpan.FromMinutes(7));

        BlogPostViewModel? capturedViewModel = null;
        var layoutViewModelFactory = A.Fake<ILayoutViewModelFactory>();
        A.CallTo(() => layoutViewModelFactory.Create(A<BlogPostViewModel>._, blogPost))
            .Invokes((BlogPostViewModel viewModel, IPublishedContent _) => capturedViewModel = viewModel);

        var publishedRequest = A.Fake<IPublishedRequest>();
        A.CallTo(() => publishedRequest.PublishedContent).Returns(blogPost);
        var httpContext = new DefaultHttpContext();
        httpContext.Features.Set(new UmbracoRouteValues(publishedRequest, new ControllerActionDescriptor()));

        var controller = new BlogPostController(
            A.Fake<IBlogPostSimilarPostsService>(),
            A.Fake<IFriendlyPublishedContentHelper>(),
            readingTimeCalculator,
            layoutViewModelFactory,
            A.Fake<ICompositeViewEngine>(),
            A.Fake<IUmbracoContextAccessor>(),
            NullLogger<BlogPostController>.Instance) {
            ControllerContext = new ControllerContext { HttpContext = httpContext }
        };

        // Act
        controller.Index();

        // Assert
        capturedViewModel.ShouldNotBeNull();
        capturedViewModel.ReadingTime.ShouldBe(TimeSpan.FromMinutes(7));
    }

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
            A.Fake<IReadingTimeCalculator>(),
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
            A.Fake<IReadingTimeCalculator>(),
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

    private static Core.Documents.BlogPost CreateBlogPost(string name, DateTime publishDate, BlockListModel? mainContent = null) {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Name).Returns(name);
        SetupProperty(content, Core.Documents.BlogPost.PropertyAliases.PublishDate, publishDate);

        if(mainContent is not null) {
            SetupProperty(content, Core.Documents.BlogPost.PropertyAliases.MainContent, mainContent);
        }

        return new Core.Documents.BlogPost(content, A.Fake<IPublishedValueFallback>());
    }

    private static void SetupProperty(IPublishedElement element, string alias, object value) {
        var property = A.Fake<IPublishedProperty>();
        A.CallTo(() => element.GetProperty(alias)).Returns(property);
        A.CallTo(() => property.HasValue(A<string?>._, A<string?>._)).Returns(true);
        A.CallTo(() => property.GetValue(A<string?>._, A<string?>._)).Returns(value);
    }
}
