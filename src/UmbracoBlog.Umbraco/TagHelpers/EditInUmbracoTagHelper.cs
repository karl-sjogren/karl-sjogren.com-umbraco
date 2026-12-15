using System.Net;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Umbraco.Cms.Core.Models.PublishedContent;

namespace UmbracoBlog.Umbraco.TagHelpers;

[HtmlTargetElement("edit-in-umbraco", TagStructure = TagStructure.NormalOrSelfClosing, Attributes = "content-key")]
[HtmlTargetElement("edit-in-umbraco", TagStructure = TagStructure.NormalOrSelfClosing, Attributes = "content")]
public class EditInUmbracoTagHelper : TagHelper {
    public ModelExpression? Content { get; set; }

    public Guid? ContentKey { get; set; }

    [ViewContext]
    public ViewContext? ViewContext { get; set; }

    public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output) {
        output.TagName = null;

        if(ViewContext is null) {
            output.SuppressOutput();
            return;
        }

        var content = Content?.Model as IPublishedContent;
        if(ContentKey is null && content is null) {
            output.SuppressOutput();
            return;
        }

        // The backoffice cookie isn't authenticated on front-end requests, so authenticate it explicitly
        var authResult = await ViewContext.HttpContext.AuthenticateBackOfficeAsync();
        if(!authResult.Succeeded) {
            output.SuppressOutput();
            return;
        }

        var editUrl = $"/umbraco/section/content/workspace/document/edit/{ContentKey ?? content?.Key}";
        var childContent = await output.GetChildContentAsync();
        output.Content.SetHtmlContent($@"<a href=""{WebUtility.HtmlEncode(editUrl)}"">{childContent.GetContent()}</a>");
    }
}
