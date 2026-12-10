import { UmbLocalizationDictionary } from "@umbraco-cms/backoffice/localization-api";

export default {
  shorthandSearchTools: {
    clearCacheAction: "Clear value cache",
    clearCacheHeadline: (indexAlias: string) => `Clear the value cache for ${indexAlias}?`,
    clearCacheContent: "This removes the cached index values for every item in this index, so content indexers and property value handlers run again on the next rebuild. The index keeps its current contents until it is rebuilt. Other indexes that contain the same items in the same state share these cached values and lose them too.",
    clearCacheConfirm: "Clear cache",
    clearCacheSuccessTitle: (indexAlias: string) => `Value cache cleared for ${indexAlias}`,
    clearCacheSuccessMessage: (itemCount: number) => `Removed cached values for ${itemCount} items. Rebuild the index to apply the changes.`,
    luceneFieldsHeadline: "Lucene fields",
    luceneFieldsFilter: "Filter fields",
    luceneFieldsCount: (count: number) => `${count} fields`,
    luceneFieldsEmpty: "The index contains no fields.",
    luceneFieldsNoMatch: "No fields match the filter.",
    luceneFieldsError: "Could not load the fields of this index.",
    luceneFieldsRefresh: "Refresh",
    luceneFieldsCopy: "Copy field name"
  }
} as UmbLocalizationDictionary;
