namespace Shorthand.UmbracoSearchTools.Models;

/// <summary>
/// A field as it is stored in the underlying Lucene index.
/// </summary>
/// <param name="Name">The Lucene field name.</param>
/// <param name="ValueType">The Examine field definition type, or <see langword="null"/> when the field has no explicit definition (Examine then treats it as full text).</param>
public record IndexFieldResponseModel(string Name, string? ValueType);
