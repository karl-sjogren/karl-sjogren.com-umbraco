import { ManifestLocalization } from "@umbraco-cms/backoffice/localization";
import { UmbLocalizationDictionary } from "@umbraco-cms/backoffice/localization-api";

const localization = import.meta.glob('./translations/*') as Record<string, () => Promise<{ default: UmbLocalizationDictionary }>>;

export const manifests: Array<UmbExtensionManifest> = [
  {
    type: "localization",
    alias: "Shorthand.UmbracoSearchTools.Localize.English",
    name: "Shorthand Umbraco Search Tools English",
    meta: {
      culture: "en"
    },
    js: localization[`./translations/en.ts`]
  } as ManifestLocalization,
  {
    type: "localization",
    alias: "Shorthand.UmbracoSearchTools.Localize.Swedish",
    name: "Shorthand Umbraco Search Tools Swedish",
    meta: {
      culture: "sv"
    },
    js: localization[`./translations/sv.ts`]
  } as ManifestLocalization
];
