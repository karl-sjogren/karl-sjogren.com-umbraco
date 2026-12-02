import { UMB_CURRENT_USER_CONTEXT, UmbCurrentUserContext, UmbCurrentUserModel } from "@umbraco-cms/backoffice/current-user";
import { css, html, customElement, state } from "@umbraco-cms/backoffice/external/lit";
import { UmbLitElement } from "@umbraco-cms/backoffice/lit-element";
import logoSvg from "../resources/logo.svg?inline";

@customElement('umbraco-blog-dashboard')
export class UmbracoBlogDashboardElement extends UmbLitElement {
  @state()
  private _currentUser?: UmbCurrentUserModel;


  constructor() {
    super();

    this.consumeContext(UMB_CURRENT_USER_CONTEXT, (instance) => {
      this._observeCurrentUser(instance);
    });
  }

  private async _observeCurrentUser(instance: UmbCurrentUserContext | undefined) {
    if (!instance) {
      console.warn('No current user context found, skipping user observation.');
      return;
    }

    this.observe(instance.currentUser, (currentUser) => {
      this._currentUser = currentUser;
    });
  }

  render() {
    return html`
            <uui-box>
                <span slot="headline">
                    <umb-localize key="dashboard_welcome_heading">dashboard_welcome_heading</umb-localize>
                </span>

                <div class="main-content">
                  <img class="umbraco-blog-logo" src=${logoSvg} alt="Umbraco Blog Logo" />

                  <p>
                      <umb-localize key="dashboard_welcome_logged_in_as_prefix">dashboard_welcome_logged_in_as_prefix</umb-localize>
                      ${this._currentUser?.name ?? 'Unknown'}<umb-localize key="dashboard_welcome_logged_in_as_suffix">dashboard_welcome_logged_in_as_suffix</umb-localize>
                  </p>

                  <p>
                      <umb-localize key="dashboard_welcome_body_line1">dashboard_welcome_body_line1</umb-localize>
                  </p>

                  <p>
                      <umb-localize key="dashboard_welcome_body_line2">dashboard_welcome_body_line2</umb-localize>
                  </p>

                  <p>
                      <umb-localize key="dashboard_welcome_body_line3">dashboard_welcome_body_line3</umb-localize>
                  </p>
                </div>
            </uui-box>
        `;
  }

  static styles = [
    css`
        :host {
            display: block;
            padding: 24px;
        }

        .main-content {
            text-align: center;
        }

        .umbraco-blog-logo {
            display: block;
            margin: 16px auto;
            max-width: 350px;
        }
    `,
  ];
}

export default UmbracoBlogDashboardElement;

declare global {
  interface HTMLElementTagNameMap {
    'umbraco-blog-dashboard': UmbracoBlogDashboardElement;
  }
}
