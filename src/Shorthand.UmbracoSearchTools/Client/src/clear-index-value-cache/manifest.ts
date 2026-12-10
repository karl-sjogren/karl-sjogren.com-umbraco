import type { ManifestEntityAction, MetaEntityActionDefaultKind } from "@umbraco-cms/backoffice/entity-action";
import { UMB_SEARCH_INDEX_ENTITY_TYPE, UMB_SEARCH_WORKSPACE_ALIAS } from "@umbraco-cms/backoffice/search-management";
import { UMB_WORKSPACE_CONDITION_ALIAS } from "@umbraco-cms/backoffice/workspace";

export const manifests: Array<UmbExtensionManifest> = [
  {
    type: "entityAction",
    kind: "default",
    alias: "Shorthand.EntityAction.SearchIndex.ClearIndexValueCache",
    name: "Shorthand Search Tools Entity Action - Clear Index Value Cache",
    weight: 90, // Right after the built-in Rebuild action (100)
    api: () => import("./clear-index-value-cache.entity-action.ts"),
    forEntityTypes: [UMB_SEARCH_INDEX_ENTITY_TYPE],
    meta: {
      icon: "icon-trash",
      label: "#shorthandSearchTools_clearCacheAction",
      additionalOptions: true
    },
    // Only on the index page. In the index list a second action turns the row's single Rebuild icon
    // into a "..." menu that mostly repeats it.
    conditions: [
      {
        alias: UMB_WORKSPACE_CONDITION_ALIAS,
        match: UMB_SEARCH_WORKSPACE_ALIAS
      }
    ]
  } as ManifestEntityAction<MetaEntityActionDefaultKind>
];
