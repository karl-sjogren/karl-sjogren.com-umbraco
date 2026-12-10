import { describe, expect, it, vi } from "vitest";

vi.mock("@umbraco-cms/backoffice/search-management", () => ({
  UMB_SEARCH_INDEX_ENTITY_TYPE: "search-index",
  UMB_SEARCH_WORKSPACE_ALIAS: "Umb.Workspace.SearchIndex",
  UMB_SEARCH_INDEX_PROVIDER_NAME_CONDITION_ALIAS: "Umb.Search.Condition.IndexProviderName"
}));
vi.mock("@umbraco-cms/backoffice/workspace", () => ({
  UMB_WORKSPACE_CONDITION_ALIAS: "Umb.Condition.WorkspaceAlias"
}));

import { manifests } from "./bundle.manifests.ts";

describe("search tools bundle", () => {
  it("registers every extension once under the Shorthand namespace", () => {
    // Arrange
    const aliases = manifests.map(manifest => manifest.alias);

    // Act & Assert
    expect(aliases).toEqual([
      "Shorthand.EntityAction.SearchIndex.ClearIndexValueCache",
      "Shorthand.UmbracoSearchTools.Localize.English",
      "Shorthand.UmbracoSearchTools.Localize.Swedish",
      "Shorthand.SearchIndexDetailBox.LuceneFields"
    ]);
    expect(new Set(aliases).size).toBe(aliases.length);
  });
});
