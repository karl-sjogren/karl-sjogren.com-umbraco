import { css, customElement, html, nothing, property, repeat, state } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import { tryExecute } from "@umbraco-cms/backoffice/resources";
import type { ManifestSearchIndexDetailBox } from "@umbraco-cms/backoffice/search-management";
import { UmbTextStyles } from "@umbraco-cms/backoffice/style";
import { UMB_ENTITY_WORKSPACE_CONTEXT } from "@umbraco-cms/backoffice/workspace";
import { getIndexFields, type IndexField } from "../api.ts";

@customElement("shorthand-lucene-fields-box")
export class ShorthandLuceneFieldsBoxElement extends UmbLitElement {
  // Set by the search index workspace, which renders every searchIndexDetailBox with its manifest
  @property({ type: Object, attribute: false })
  public manifest?: ManifestSearchIndexDetailBox;

  @state()
  private _fields: Array<IndexField> = [];

  @state()
  private _filter = "";

  @state()
  private _loading = false;

  @state()
  private _failed = false;

  #indexAlias?: string;

  constructor() {
    super();

    this.consumeContext(UMB_ENTITY_WORKSPACE_CONTEXT, (context) => {
      this.observe(
        context?.unique,
        (unique) => {
          if (!unique || unique === this.#indexAlias) {
            return;
          }

          this.#indexAlias = unique;
          void this.#load();
        },
        "_observeUnique"
      );
    });
  }

  async #load() {
    if (!this.#indexAlias) {
      return;
    }

    this._loading = true;
    this._failed = false;

    const { data, error } = await tryExecute(this, getIndexFields(this.#indexAlias), { disableNotifications: true });

    this._loading = false;
    this._failed = !!error;
    this._fields = data ?? [];
  }

  get #filteredFields(): Array<IndexField> {
    const filter = this._filter.trim().toLowerCase();
    if (!filter) {
      return this._fields;
    }

    return this._fields.filter(field => field.name.toLowerCase().includes(filter));
  }

  #onFilterInput(e: InputEvent) {
    this._filter = (e.target as HTMLInputElement).value;
  }

  #renderBody() {
    if (this._loading && this._fields.length === 0) {
      return html`<uui-loader-bar></uui-loader-bar>`;
    }

    if (this._failed) {
      return html`<p class="message">${this.localize.term("shorthandSearchTools_luceneFieldsError")}</p>`;
    }

    if (this._fields.length === 0) {
      return html`<p class="message">${this.localize.term("shorthandSearchTools_luceneFieldsEmpty")}</p>`;
    }

    const fields = this.#filteredFields;

    return html`
      <div class="toolbar">
        <uui-input
          type="search"
          label=${this.localize.term("shorthandSearchTools_luceneFieldsFilter")}
          placeholder=${this.localize.term("shorthandSearchTools_luceneFieldsFilter")}
          .value=${this._filter}
          @input=${this.#onFilterInput}>
          <uui-icon name="icon-search" slot="prepend"></uui-icon>
        </uui-input>
        <span class="count">${this.localize.term("shorthandSearchTools_luceneFieldsCount", fields.length)}</span>
      </div>
      ${fields.length === 0
        ? html`<p class="message">${this.localize.term("shorthandSearchTools_luceneFieldsNoMatch")}</p>`
        : html`
          <ul class="fields">
            ${repeat(
              fields,
              field => field.name,
              field => html`
                <li>
                  <span class="name">${field.name}</span>
                  ${field.valueType ? html`<uui-tag look="secondary">${field.valueType}</uui-tag>` : nothing}
                  <uui-button-copy-text
                    .text=${field.name}
                    look="placeholder"
                    compact
                    label=${this.localize.term("shorthandSearchTools_luceneFieldsCopy")}></uui-button-copy-text>
                </li>
              `
            )}
          </ul>
        `}
    `;
  }

  override render() {
    const headline = this.manifest?.meta?.label
      ? this.localize.string(this.manifest.meta.label)
      : (this.manifest?.name ?? "");

    return html`
      <uui-box headline=${headline}>
        <uui-button
          slot="header-actions"
          compact
          look="secondary"
          label=${this.localize.term("shorthandSearchTools_luceneFieldsRefresh")}
          .state=${this._loading ? "waiting" : undefined}
          ?disabled=${this._loading}
          @click=${() => this.#load()}>
          <uui-icon name="icon-refresh"></uui-icon>
        </uui-button>
        ${this.#renderBody()}
      </uui-box>
    `;
  }

  static override readonly styles = [
    UmbTextStyles,
    css`
      :host {
        display: block;
      }

      .toolbar {
        display: flex;
        align-items: center;
        gap: var(--uui-size-space-4);
        margin-bottom: var(--uui-size-space-4);
      }

      .toolbar uui-input {
        flex: 1;
      }

      .toolbar uui-icon {
        padding-left: var(--uui-size-space-2);
      }

      .count {
        color: var(--uui-color-text-alt);
        white-space: nowrap;
      }

      .fields {
        list-style: none;
        margin: 0;
        padding: 0;
        max-height: 480px;
        overflow-y: auto;
      }

      .fields li {
        display: flex;
        align-items: center;
        gap: var(--uui-size-space-2);
        padding: var(--uui-size-space-1) 0;
        border-bottom: 1px solid var(--uui-color-divider);
      }

      .fields li:last-child {
        border-bottom: none;
      }

      .name {
        flex: 1;
        min-width: 0;
        font-family: var(--uui-font-family-monospace, monospace);
        word-break: break-all;
      }

      .fields uui-button-copy-text {
        opacity: 0;
        transition: opacity 0.15s ease;
      }

      .fields li:hover uui-button-copy-text,
      .fields li:focus-within uui-button-copy-text {
        opacity: 1;
      }

      .message {
        margin: 0;
        color: var(--uui-color-text-alt);
      }
    `
  ];
}

export default ShorthandLuceneFieldsBoxElement;

declare global {
  interface HTMLElementTagNameMap {
    "shorthand-lucene-fields-box": ShorthandLuceneFieldsBoxElement;
  }
}
