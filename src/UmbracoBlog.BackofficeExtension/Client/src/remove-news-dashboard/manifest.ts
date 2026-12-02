export const manifests: Array<UmbExtensionManifest> =[
  {
    name: "Remove News Dashboard",
    alias: "RemoveNewsDashboard",
    type: "backofficeEntryPoint",
    js: () => import("./entrypoint"),
  } as UmbExtensionManifest
];
