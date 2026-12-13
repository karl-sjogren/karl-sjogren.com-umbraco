using Microsoft.AspNetCore.Mvc;
using UmbracoBlog.Core.Contracts;

namespace UmbracoBlog.Umbraco.Features.ErrorPage;

public class ErrorPageController : Controller {
    private readonly ISiteSettingsHelper _siteSettingsHelper;
    private readonly ILayoutViewModelFactory _layoutViewModelFactory;
    private readonly ILogger<ErrorPageController> _logger;

    public ErrorPageController(
            ISiteSettingsHelper siteSettingsHelper,
            ILayoutViewModelFactory layoutViewModelFactory,
            ILogger<ErrorPageController> logger) {
        _siteSettingsHelper = siteSettingsHelper;
        _layoutViewModelFactory = layoutViewModelFactory;
        _logger = logger;
    }

    [HttpGet]
    [Route("error")]
    public IActionResult Index() {
        if(Response.StatusCode != StatusCodes.Status500InternalServerError) {
            return Redirect("/");
        }

        var siteSettings = _siteSettingsHelper.GetSiteSettings();

        if(siteSettings is not null) {
            var errorPage = siteSettings.ErrorPage as Core.Documents.ErrorPage;

            if(errorPage is not null) {
                Response.StatusCode = 500;

                var layoutViewModel = _layoutViewModelFactory.Create(errorPage, errorPage);
                return View(layoutViewModel);
            }
        }

        Response.StatusCode = 500;
        return View("~/Views/ErrorFallback.cshtml");
    }
}
