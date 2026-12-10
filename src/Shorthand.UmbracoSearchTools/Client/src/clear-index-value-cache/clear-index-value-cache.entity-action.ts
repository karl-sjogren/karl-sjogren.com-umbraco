import { UmbEntityActionBase } from "@umbraco-cms/backoffice/entity-action";
import { UmbLocalizationController } from "@umbraco-cms/backoffice/localization-api";
import { umbConfirmModal } from "@umbraco-cms/backoffice/modal";
import { UMB_NOTIFICATION_CONTEXT } from "@umbraco-cms/backoffice/notification";
import { tryExecute } from "@umbraco-cms/backoffice/resources";
import { clearIndexValueCache } from "../api.ts";

export class ShorthandClearIndexValueCacheEntityAction extends UmbEntityActionBase<never> {
  #localize = new UmbLocalizationController(this);

  override async execute(): Promise<void> {
    // The unique of a search-index entity is the index alias
    const indexAlias = this.args.unique;
    if (!indexAlias) {
      throw new Error("The index alias is missing");
    }

    try {
      await umbConfirmModal(this, {
        headline: this.#localize.term("shorthandSearchTools_clearCacheHeadline", indexAlias),
        content: this.#localize.term("shorthandSearchTools_clearCacheContent"),
        color: "danger",
        confirmLabel: this.#localize.term("shorthandSearchTools_clearCacheConfirm")
      });
    } catch {
      // The modal rejects when it is cancelled
      return;
    }

    const { data, error } = await tryExecute(this, clearIndexValueCache(indexAlias));
    if (error || !data) {
      return;
    }

    const notificationContext = await this.getContext(UMB_NOTIFICATION_CONTEXT);
    notificationContext?.peek("positive", {
      data: {
        headline: this.#localize.term("shorthandSearchTools_clearCacheSuccessTitle", indexAlias),
        message: this.#localize.term("shorthandSearchTools_clearCacheSuccessMessage", data.itemCount)
      }
    });
  }
}

export { ShorthandClearIndexValueCacheEntityAction as api };
