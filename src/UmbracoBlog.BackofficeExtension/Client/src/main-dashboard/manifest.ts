import { ManifestDashboard } from "@umbraco-cms/backoffice/dashboard";

export const manifests: Array<UmbExtensionManifest> =[
  {
    type: "dashboard",
    name: "UmbracoBlog Dashboard",
    alias: "UmbracoBlog.Dashboard",
    elementName: "umbraco-blog-dashboard",
    js: () => import("./element"),
    weight: 1000,
    meta: {
      label: "Karls Umbraco Blog",
      pathname: "umbraco-blog-dashboard"
    },
    conditions: [
      {
        alias: "Umb.Condition.SectionAlias",
        match: "Umb.Section.Content"
      }
    ]
  } as ManifestDashboard
];
