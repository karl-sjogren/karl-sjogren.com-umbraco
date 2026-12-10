import { beforeEach, describe, expect, it, vi } from "vitest";

const notificationContext = vi.hoisted(() => ({ peek: vi.fn() }));
const umbConfirmModal = vi.hoisted(() => vi.fn());
const clearIndexValueCache = vi.hoisted(() => vi.fn());

vi.mock("@umbraco-cms/backoffice/entity-action", () => ({
  UmbEntityActionBase: class {
    args: unknown;
    constructor(_host: unknown, args: unknown) {
      this.args = args;
    }
    async getContext(token: string) {
      return token === "UMB_NOTIFICATION_CONTEXT" ? notificationContext : undefined;
    }
  }
}));
vi.mock("@umbraco-cms/backoffice/localization-api", () => ({
  UmbLocalizationController: class {
    term(key: string, ...args: unknown[]) {
      return args.length > 0 ? `${key}(${args.join("|")})` : key;
    }
  }
}));
vi.mock("@umbraco-cms/backoffice/modal", () => ({ umbConfirmModal }));
vi.mock("@umbraco-cms/backoffice/notification", () => ({ UMB_NOTIFICATION_CONTEXT: "UMB_NOTIFICATION_CONTEXT" }));
vi.mock("@umbraco-cms/backoffice/resources", () => ({
  // Like the real tryExecute: resolves to the response, or to the error the request failed with
  tryExecute: async (_host: unknown, promise: Promise<unknown>) => {
    try {
      return await promise;
    } catch (error) {
      return { error };
    }
  }
}));
vi.mock("../api.ts", () => ({ clearIndexValueCache }));

import { ShorthandClearIndexValueCacheEntityAction } from "./clear-index-value-cache.entity-action.ts";

function createAction(unique: string | null) {
  return new ShorthandClearIndexValueCacheEntityAction({} as never, {
    entityType: "search-index",
    unique,
    meta: undefined as never
  });
}

describe("clear index value cache action", () => {
  beforeEach(() => {
    umbConfirmModal.mockReset().mockResolvedValue(undefined);
    clearIndexValueCache.mockReset().mockResolvedValue({ data: { itemCount: 6 } });
    notificationContext.peek.mockReset();
  });

  it("asks for confirmation naming the index before clearing", async () => {
    // Act
    await createAction("Umb_Media").execute();

    // Assert
    expect(umbConfirmModal).toHaveBeenCalledWith(expect.anything(), {
      headline: "shorthandSearchTools_clearCacheHeadline(Umb_Media)",
      content: "shorthandSearchTools_clearCacheContent",
      color: "danger",
      confirmLabel: "shorthandSearchTools_clearCacheConfirm"
    });
  });

  it("clears the cache of the index and reports how many items were cleared", async () => {
    // Act
    await createAction("Umb_Media").execute();

    // Assert
    expect(clearIndexValueCache).toHaveBeenCalledWith("Umb_Media");
    expect(notificationContext.peek).toHaveBeenCalledWith("positive", {
      data: {
        headline: "shorthandSearchTools_clearCacheSuccessTitle(Umb_Media)",
        message: "shorthandSearchTools_clearCacheSuccessMessage(6)"
      }
    });
  });

  it("does nothing when the confirmation is cancelled", async () => {
    // Arrange
    umbConfirmModal.mockRejectedValue(undefined);

    // Act
    await createAction("Umb_Media").execute();

    // Assert
    expect(clearIndexValueCache).not.toHaveBeenCalled();
    expect(notificationContext.peek).not.toHaveBeenCalled();
  });

  it("leaves failures to the error notification of tryExecute", async () => {
    // Arrange
    clearIndexValueCache.mockRejectedValue(new Error("Not found"));

    // Act
    await createAction("Umb_Media").execute();

    // Assert
    expect(notificationContext.peek).not.toHaveBeenCalled();
  });

  it("refuses to run without an index alias", async () => {
    // Act & Assert
    await expect(createAction(null).execute()).rejects.toThrow("The index alias is missing");
    expect(umbConfirmModal).not.toHaveBeenCalled();
  });
});
