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
        var currentPost = CreateBlogPost("Current", DateTime.UnixEpoch);
        var similarPost = CreateBlogPost("Related", new DateTime(2026, 12, 1));
        var similarService = A.Fake<IBlogPostSimilarPostsService>();
        var friendlyHelper = A.Fake<IFriendlyPublishedContentHelper>();
        A.CallTo(() => similarService.GetSimilarPosts(currentPost, 6))
            .Returns([similarPost]);
        A.CallTo(() => friendlyHelper.Url(similarPost, A<string?>._, A<UrlMode>._))
            .Returns("https://example.com/related");
        var controller = new BlogPostController(
            similarService,
            friendlyHelper,
            A.Fake<ILayoutViewModelFactory>(),
            A.Fake<ICompositeViewEngine>(),
            A.Fake<IUmbracoContextAccessor>(),
            NullLogger<BlogPostController>.Instance);

        var results = controller.GetSimilarPostViewModels(currentPost);

        results.ShouldHaveSingleItem().ShouldBe(new BlogPostSimilarPostViewModel(
            "Related",
            new DateTime(2026, 12, 1),
            "https://example.com/related"));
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
