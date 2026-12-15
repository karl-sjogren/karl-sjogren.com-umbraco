using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.Extensions.DependencyInjection;
using Umbraco.Cms.Core;
using Umbraco.Cms.Core.Models.PublishedContent;
using UmbracoBlog.Umbraco.TagHelpers;

namespace UmbracoBlog.Umbraco.Tests.TagHelpers;

public class EditInUmbracoTagHelperTests {
    private static readonly Guid _contentKey = Guid.Parse("8a1f3c52-6d0e-4b7a-9c21-3f5e7d9b0a14");

    private readonly IAuthenticationService _authenticationService = A.Fake<IAuthenticationService>();

    [Fact]
    public async Task ProcessAsync_ContentNotProvided_RemovesTagWithoutOutputAsync() {
        // Arrange
        var tagHelper = CreateTagHelper();
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
        A.CallTo(() => _authenticationService.AuthenticateAsync(A<HttpContext>._, A<string?>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ProcessAsync_ModelIsNotPublishedContent_RemovesTagWithoutOutputAsync() {
        // Arrange
        var tagHelper = CreateTagHelper(new object());
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
        A.CallTo(() => _authenticationService.AuthenticateAsync(A<HttpContext>._, A<string?>._)).MustNotHaveHappened();
    }

    [Fact]
    public async Task ProcessAsync_ViewContextMissing_RemovesTagWithoutOutputAsync() {
        // Arrange
        var tagHelper = CreateTagHelper(CreateContent());
        tagHelper.ViewContext = null;
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
    }

    [Fact]
    public async Task ProcessAsync_NotSignedInToBackOffice_RemovesTagWithoutOutputAsync() {
        // Arrange
        A.CallTo(() => _authenticationService.AuthenticateAsync(A<HttpContext>._, A<string?>._))
            .Returns(AuthenticateResult.NoResult());

        var tagHelper = CreateTagHelper(CreateContent());
        var output = CreateOutput();

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBeEmpty();
    }

    [Fact]
    public async Task ProcessAsync_SignedInToBackOffice_RendersEditLinkWithChildContentAsync() {
        // Arrange
        A.CallTo(() => _authenticationService.AuthenticateAsync(A<HttpContext>._, A<string?>._))
            .Returns(AuthenticateResult.NoResult());
        A.CallTo(() => _authenticationService.AuthenticateAsync(A<HttpContext>._, Constants.Security.BackOfficeAuthenticationType))
            .Returns(CreateSuccessResult(Constants.Security.BackOfficeAuthenticationType));

        var tagHelper = CreateTagHelper(CreateContent());
        var output = CreateOutput("Edit page");

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.TagName.ShouldBeNull();
        output.Content.GetContent().ShouldBe($"<a href=\"/umbraco/section/content/workspace/document/edit/{_contentKey}\">Edit page</a>");
    }

    [Fact]
    public async Task ProcessAsync_SignedInWithExternalBackOfficeLogin_RendersEditLinkAsync() {
        // Arrange
        A.CallTo(() => _authenticationService.AuthenticateAsync(A<HttpContext>._, A<string?>._))
            .Returns(AuthenticateResult.NoResult());
        A.CallTo(() => _authenticationService.AuthenticateAsync(A<HttpContext>._, Constants.Security.BackOfficeExternalAuthenticationType))
            .Returns(CreateSuccessResult(Constants.Security.BackOfficeExternalAuthenticationType));

        var tagHelper = CreateTagHelper(CreateContent());
        var output = CreateOutput("Edit page");

        // Act
        await tagHelper.ProcessAsync(CreateContext(), output);

        // Assert
        output.Content.GetContent().ShouldContain($"/umbraco/section/content/workspace/document/edit/{_contentKey}");
    }

    private EditInUmbracoTagHelper CreateTagHelper(object? model = null) {
        var services = new ServiceCollection()
            .AddSingleton(_authenticationService)
            .BuildServiceProvider();

        var httpContext = new DefaultHttpContext {
            RequestServices = services
        };

        return new EditInUmbracoTagHelper {
            Content = model is null ? null : CreateModelExpression(model),
            ViewContext = new ViewContext { HttpContext = httpContext }
        };
    }

    private static ModelExpression CreateModelExpression(object model) {
        var metadataProvider = new EmptyModelMetadataProvider();
        var explorer = metadataProvider.GetModelExplorerForType(model.GetType(), model);
        return new ModelExpression(nameof(EditInUmbracoTagHelper.Content), explorer);
    }

    private static IPublishedContent CreateContent() {
        var content = A.Fake<IPublishedContent>();
        A.CallTo(() => content.Key).Returns(_contentKey);
        return content;
    }

    private static AuthenticateResult CreateSuccessResult(string scheme) {
        var principal = new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.Name, "editor")], scheme));
        return AuthenticateResult.Success(new AuthenticationTicket(principal, scheme));
    }

    private static TagHelperContext CreateContext() =>
        new([], new Dictionary<object, object>(), "test");

    private static TagHelperOutput CreateOutput(string childContent = "") =>
        new(
            "edit-in-umbraco",
            [],
            (_, _) => Task.FromResult(new DefaultTagHelperContent().SetContent(childContent)));
}
