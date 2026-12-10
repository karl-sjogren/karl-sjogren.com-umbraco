import { manifests as clearIndexValueCache } from "./clear-index-value-cache/manifest.ts";
import { manifests as localization } from "./localization/manifest.ts";
import { manifests as luceneFields } from "./lucene-fields/manifest.ts";

// Collates the manifests from the different parts of the extension, loaded from umbraco-package.json
export const manifests: Array<UmbExtensionManifest> = [
  ...clearIndexValueCache,
  ...localization,
  ...luceneFields
];
