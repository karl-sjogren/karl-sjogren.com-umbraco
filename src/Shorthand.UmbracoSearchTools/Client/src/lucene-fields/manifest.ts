import {
  type ManifestSearchIndexDetailBox,
  UMB_SEARCH_INDEX_PROVIDER_NAME_CONDITION_ALIAS
} from "@umbraco-cms/backoffice/search-management";

// The provider name the Examine search provider reports. Umbraco has no exported constant for it.
export const EXAMINE_SEARCH_PROVIDER_NAME = "search-examine-provider";

export const manifests: Array<UmbExtensionManifest> = [
  {
    type: "searchIndexDetailBox",
    alias: "Shorthand.SearchIndexDetailBox.LuceneFields",
    name: "Shorthand Search Tools - Lucene Fields Box",
    weight: 50, // Below the built-in index information box (100) in the right column
    element: () => import("./lucene-fields-box.element.ts"),
    meta: {
      label: "#shorthandSearchTools_luceneFieldsHeadline",
      column: "right"
    },
    conditions: [
      {
        alias: UMB_SEARCH_INDEX_PROVIDER_NAME_CONDITION_ALIAS,
        match: EXAMINE_SEARCH_PROVIDER_NAME
      }
    ]
  } as ManifestSearchIndexDetailBox
];
