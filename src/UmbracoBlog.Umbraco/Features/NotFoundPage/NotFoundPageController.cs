using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Umbraco.Cms.Core.Web;
using Umbraco.Cms.Web.Common.Controllers;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.NotFoundPage;

public class NotFoundPageController : RenderController {
    private readonly ILayoutViewModelFactory _layoutViewModelFactory;
    private readonly ILogger<NotFoundPageController> _logger;

    public NotFoundPageController(
            ILayoutViewModelFactory layoutViewModelFactory,
            ICompositeViewEngine compositeViewEngine,
            IUmbracoContextAccessor umbracoContextAccessor,
            ILogger<NotFoundPageController> logger)
        : base(logger, compositeViewEngine, umbracoContextAccessor) {
        _layoutViewModelFactory = layoutViewModelFactory;
        _logger = logger;
    }

    public override IActionResult Index() {
        var notFoundPage = CurrentPage as Core.Documents.NotFoundPage;
        if(notFoundPage == null) {
            return NotFound();
        }

        var layoutViewModel = _layoutViewModelFactory.Create(notFoundPage, notFoundPage);

        Response.StatusCode = 404;
        return View(layoutViewModel);
    }
}
