import { describe, expect, it, vi } from "vitest";

vi.mock("@umbraco-cms/backoffice/search-management", () => ({
  UMB_SEARCH_INDEX_ENTITY_TYPE: "search-index",
  UMB_SEARCH_WORKSPACE_ALIAS: "Umb.Workspace.SearchIndex"
}));
vi.mock("@umbraco-cms/backoffice/workspace", () => ({
  UMB_WORKSPACE_CONDITION_ALIAS: "Umb.Condition.WorkspaceAlias"
}));

import { manifests } from "./manifest.ts";

describe("clear index value cache action", () => {
  it("is an entity action for search indexes, shown after Rebuild", () => {
    // Arrange
    const action = manifests.find(manifest => manifest.alias === "Shorthand.EntityAction.SearchIndex.ClearIndexValueCache");

    // Act & Assert
    expect(action).toMatchObject({
      type: "entityAction",
      kind: "default",
      weight: 90,
      forEntityTypes: ["search-index"],
      meta: {
        icon: "icon-trash",
        label: "#shorthandSearchTools_clearCacheAction",
        additionalOptions: true
      }
    });
    expect(action).toHaveProperty("api");
  });

  it("is only shown on the index page, not in the rows of the index list", () => {
    // Arrange
    const action = manifests.find(manifest => manifest.alias === "Shorthand.EntityAction.SearchIndex.ClearIndexValueCache");

    // Act & Assert
    expect((action as { conditions?: unknown }).conditions).toEqual([
      { alias: "Umb.Condition.WorkspaceAlias", match: "Umb.Workspace.SearchIndex" }
    ]);
  });
});
