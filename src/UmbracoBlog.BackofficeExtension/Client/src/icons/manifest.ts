export const manifests: Array<UmbExtensionManifest> = [
  {
    type: "icons",
    alias: "UmbracoBlog.Icons",
    name: "Umbraco Blog Icons",
    js: () => import("./icons.ts"),
  }
];
