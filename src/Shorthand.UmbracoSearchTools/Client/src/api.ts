import { umbHttpClient } from "@umbraco-cms/backoffice/http-client";

// The backoffice's own client already carries the cookie based authentication, so the two endpoints
// are called through it directly instead of through a generated SDK.
const API_BASE = "/umbraco/shorthand-search-tools/api/v1";

export type IndexField = {
  name: string;
  valueType: string | null;
};

export type ClearIndexValueCacheResult = {
  itemCount: number;
};

export const clearIndexValueCache = (indexAlias: string) =>
  umbHttpClient.delete<{ 200: ClearIndexValueCacheResult }, unknown, true>({
    url: `${API_BASE}/indexes/{indexAlias}/value-cache`,
    path: { indexAlias }
  });

export const getIndexFields = (indexAlias: string) =>
  umbHttpClient.get<{ 200: Array<IndexField> }, unknown, true>({
    url: `${API_BASE}/indexes/{indexAlias}/fields`,
    path: { indexAlias }
  });
