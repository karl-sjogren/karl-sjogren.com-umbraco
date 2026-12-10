import { describe, expect, it, vi } from "vitest";

vi.mock("@umbraco-cms/backoffice/search-management", () => ({
  UMB_SEARCH_INDEX_PROVIDER_NAME_CONDITION_ALIAS: "Umb.Search.Condition.IndexProviderName"
}));

import { manifests } from "./manifest.ts";

describe("Lucene fields box", () => {
  it("is a detail box in the right column of the index page, below the index information", () => {
    // Arrange
    const box = manifests.find(manifest => manifest.alias === "Shorthand.SearchIndexDetailBox.LuceneFields");

    // Act & Assert
    expect(box).toMatchObject({
      type: "searchIndexDetailBox",
      weight: 50,
      meta: {
        label: "#shorthandSearchTools_luceneFieldsHeadline",
        column: "right"
      }
    });
    expect(box).toHaveProperty("element");
  });

  it("is only shown for indexes from the Examine provider", () => {
    // Arrange
    const box = manifests.find(manifest => manifest.alias === "Shorthand.SearchIndexDetailBox.LuceneFields");

    // Act & Assert
    expect((box as { conditions?: unknown }).conditions).toEqual([
      { alias: "Umb.Search.Condition.IndexProviderName", match: "search-examine-provider" }
    ]);
  });
});
