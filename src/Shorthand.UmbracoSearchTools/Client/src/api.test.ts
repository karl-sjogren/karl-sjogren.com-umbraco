import { beforeEach, describe, expect, it, vi } from "vitest";

const httpClient = vi.hoisted(() => ({ get: vi.fn(), delete: vi.fn() }));
vi.mock("@umbraco-cms/backoffice/http-client", () => ({ umbHttpClient: httpClient }));

import { clearIndexValueCache, getIndexFields } from "./api.ts";

describe("search tools API", () => {
  beforeEach(() => {
    httpClient.get.mockReset();
    httpClient.delete.mockReset();
  });

  it("clears the value cache of one index through the backoffice client", async () => {
    // Arrange
    httpClient.delete.mockResolvedValue({ data: { itemCount: 6 } });

    // Act
    const result = await clearIndexValueCache("Umb_Media");

    // Assert
    expect(result).toEqual({ data: { itemCount: 6 } });
    expect(httpClient.delete).toHaveBeenCalledWith({
      url: "/umbraco/shorthand-search-tools/api/v1/indexes/{indexAlias}/value-cache",
      path: { indexAlias: "Umb_Media" }
    });
  });

  it("requests the fields of one index through the backoffice client", async () => {
    // Arrange
    httpClient.get.mockResolvedValue({ data: [] });

    // Act
    await getIndexFields("Umb_PublishedContent");

    // Assert
    expect(httpClient.get).toHaveBeenCalledWith({
      url: "/umbraco/shorthand-search-tools/api/v1/indexes/{indexAlias}/fields",
      path: { indexAlias: "Umb_PublishedContent" }
    });
  });
});
