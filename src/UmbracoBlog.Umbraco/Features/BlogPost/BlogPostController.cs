using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Shorthand.UmbracoHelpers;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.BlogPost;

public class BlogPostController : RenderController {
    private readonly IBlogPostSimilarPostsService _blogPostSimilarPostsService;
    private readonly IFriendlyPublishedContentHelper _friendlyPublishedContentHelper;
    private readonly IReadingTimeCalculator _readingTimeCalculator;
    private readonly ILayoutViewModelFactory _layoutViewModelFactory;
    private readonly ILogger<BlogPostController> _logger;

    public BlogPostController(
            IBlogPostSimilarPostsService blogPostSimilarPostsService,
            IFriendlyPublishedContentHelper friendlyPublishedContentHelper,
            IReadingTimeCalculator readingTimeCalculator,
            ILayoutViewModelFactory layoutViewModelFactory,
            ICompositeViewEngine compositeViewEngine,
            IUmbracoContextAccessor umbracoContextAccessor,
            ILogger<BlogPostController> logger)
        : base(logger, compositeViewEngine, umbracoContextAccessor) {
        _blogPostSimilarPostsService = blogPostSimilarPostsService;
        _friendlyPublishedContentHelper = friendlyPublishedContentHelper;
        _readingTimeCalculator = readingTimeCalculator;
        _layoutViewModelFactory = layoutViewModelFactory;
        _logger = logger;
    }

    public override IActionResult Index() {
        var blogPost = CurrentPage as Core.Documents.BlogPost;
        if(blogPost == null) {
            return NotFound();
        }

        var similarViewModels = GetSimilarPostViewModels(blogPost);
        var readingTime = _readingTimeCalculator.Calculate(blogPost.MainContent);

        var viewModel = new BlogPostViewModel(blogPost, similarViewModels, readingTime);

        var layoutViewModel = _layoutViewModelFactory.Create(viewModel, blogPost);
        return View(layoutViewModel);
    }

    internal ICollection<BlogPostSimilarPostViewModel> GetSimilarPostViewModels(Core.Documents.BlogPost blogPost) {
        const int targetMaxResults = 6;

        var similarPosts = _blogPostSimilarPostsService.GetSimilarPosts(blogPost, targetMaxResults, 2);
        if(similarPosts.Count < targetMaxResults) {
            var additionalPosts = _blogPostSimilarPostsService.GetSimilarPosts(blogPost, targetMaxResults, 1);
            similarPosts = similarPosts
                .Concat(additionalPosts)
                .Distinct()
                .Take(targetMaxResults)
                .ToList();
        }

        return similarPosts
            .Select(p => new BlogPostSimilarPostViewModel(
                p.Name,
                p.PublishDate,
                _friendlyPublishedContentHelper.Url(p)))
            .ToArray();
    }
}
