using Examine;
using Microsoft.AspNetCore.Mvc;
using Shorthand.UmbracoSearchTools.Controllers;
using Shorthand.UmbracoSearchTools.Models;
using Umbraco.Cms.Search.Provider.Examine.Services;

namespace Shorthand.UmbracoSearchTools.Tests.Controllers;

public class IndexFieldsControllerTests {
    private readonly IExamineManager _examineManager = A.Fake<IExamineManager>();
    private readonly IActiveIndexManager _activeIndexManager = A.Fake<IActiveIndexManager>();

    public IndexFieldsControllerTests() {
        A.CallTo(() => _activeIndexManager.ResolveActiveIndexName(A<string>._))
            .ReturnsLazily((string alias) => alias);
    }

    [Fact]
    public void GetFields_UnknownIndex_ReturnsNotFound() {
        IIndex? index = null;
        A.CallTo(() => _examineManager.TryGetIndex("Unknown_Index", out index)).Returns(false);

        var result = CreateController().GetFields("Unknown_Index");

        result.ShouldBeOfType<NotFoundResult>();
    }

    [Fact]
    public void GetFields_IndexWithoutStats_ReturnsNotFound() {
        SetupIndex("Umb_Media", A.Fake<IIndex>());

        var result = CreateController().GetFields("Umb_Media");

        result.ShouldBeOfType<NotFoundResult>();
    }

    [Fact]
    public void GetFields_LuceneIndex_ReturnsFieldNamesSortedOrdinallyWithTheirDefinitionTypes() {
        var index = CreateIndexWithStats(
            ["b_field", "Field_Umb_Level_integers", "$facets", "a_field"],
            new FieldDefinition("Field_Umb_Level_integers", FieldDefinitionTypes.Integer),
            new FieldDefinition("a_field", FieldDefinitionTypes.FullTextSortable));
        SetupIndex("Umb_Media", index);

        var result = CreateController().GetFields("Umb_Media");

        var fields = result.ShouldBeOfType<OkObjectResult>().Value.ShouldBeAssignableTo<IEnumerable<IndexFieldResponseModel>>()!;
        fields.ShouldBe([
            new IndexFieldResponseModel("$facets", null),
            new IndexFieldResponseModel("Field_Umb_Level_integers", FieldDefinitionTypes.Integer),
            new IndexFieldResponseModel("a_field", FieldDefinitionTypes.FullTextSortable),
            new IndexFieldResponseModel("b_field", null)
        ]);
    }

    [Fact]
    public void GetFields_ZeroDowntimeIndexing_ReadsTheActivePhysicalIndex() {
        A.CallTo(() => _activeIndexManager.ResolveActiveIndexName("Umb_Media")).Returns("Umb_Media_B");
        SetupIndex("Umb_Media_B", CreateIndexWithStats(["Field_Umb_Id_keywords"]));

        var result = CreateController().GetFields("Umb_Media");

        var fields = result.ShouldBeOfType<OkObjectResult>().Value.ShouldBeAssignableTo<IEnumerable<IndexFieldResponseModel>>()!;
        fields.Select(field => field.Name).ShouldBe(["Field_Umb_Id_keywords"]);
    }

    private IndexFieldsController CreateController() => new(_examineManager, _activeIndexManager);

    private void SetupIndex(string name, IIndex index) {
        IIndex? ignored = null;
        A.CallTo(() => _examineManager.TryGetIndex(name, out ignored))
            .Returns(true)
            .AssignsOutAndRefParameters(index);
    }

    private static IIndex CreateIndexWithStats(IEnumerable<string> fieldNames, params FieldDefinition[] definitions) {
        var index = A.Fake<IIndex>(options => options.Implements<IIndexStats>());
        A.CallTo(() => ((IIndexStats)index).GetFieldNames()).Returns(fieldNames);
        A.CallTo(() => index.FieldDefinitions).Returns(new ReadOnlyFieldDefinitionCollection(definitions));
        return index;
    }
}
