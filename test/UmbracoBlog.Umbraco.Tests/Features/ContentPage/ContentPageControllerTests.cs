using Microsoft.AspNetCore.Mvc.ViewEngines;
using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Cms.Core.Web;
using UmbracoBlog.Core.Contracts;
using UmbracoBlog.Core.ViewModels;
using UmbracoBlog.Umbraco.Features.ContentPage;

namespace UmbracoBlog.Umbraco.Tests.Features.ContentPage;

public class ContentPageControllerTests {
    [Fact]
    public void GetLayoutViewModel_ContentPage_UsesPageAsContentAndViewModel() {
        var factory = A.Fake<ILayoutViewModelFactory>();
        var contentPage = new Core.Documents.ContentPage(
            A.Fake<IPublishedContent>(),
            A.Fake<IPublishedValueFallback>());
        var expected = new LayoutViewModel<Core.Documents.ContentPage>(contentPage) {
            MetaTitle = "Content",
            Url = "/content",
            CanonicalUrl = "https://example.com/content",
            SiteSettings = null,
            CopyrightYear = 2026
        };
        A.CallTo(() => factory.Create(contentPage, contentPage)).Returns(expected);
        var controller = new ContentPageController(
            factory,
            A.Fake<ICompositeViewEngine>(),
            A.Fake<IUmbracoContextAccessor>(),
            NullLogger<ContentPageController>.Instance);

        var result = controller.GetLayoutViewModel(contentPage);

        result.ShouldBeSameAs(expected);
    }
}
