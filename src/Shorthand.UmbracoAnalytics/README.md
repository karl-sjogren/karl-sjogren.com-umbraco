# Shorthand.UmbracoAnalytics

Cookieless, privacy-friendly analytics that run inside Umbraco. It is modelled on
[Plausible](https://plausible.io/data-policy): no cookies, no local storage for tracking, and no IP
addresses or user agents stored anywhere.

## How visitors are counted

Each request is turned into a visitor hash:

```
hash = first 8 bytes of HMAC-SHA256(daily salt, host | client IP | user agent)
```

The salt is random, is created per day in the configured time zone, and is deleted once it is no longer
needed (after two days). Once the salt is gone, a hash can't be recreated or linked back to anyone. The IP
address and user agent are only used to calculate the hash, plus the device, browser and operating
system, and are then discarded.

This has a few consequences:

- **Daily unique visitors** are exact.
- **Weekly, monthly and multi-day unique visitors** are the *sum of daily unique visitors*, because
  the same person gets a new hash every day. The backoffice labels these figures accordingly.
- **Sessions** are visits that end after 30 minutes of inactivity. A session continues past midnight,
  because yesterday's hash is checked too.
- **Refreshes** don't count as new page views. A page view only counts when the path differs from the
  previous page in the same session.
- **Time on page** counts only the time the tab was visible, and is capped per event.

## Setup

1. Reference the project (or package). The composer registers everything, including the database
   migrations, which run at startup. Only SQL Server is supported for now.
2. Add the tag helper to `_ViewImports.cshtml` and the script tag to your layout:

   ```cshtml
   @addTagHelper *, Shorthand.UmbracoAnalytics
   ```

   ```cshtml
   <umbraco-analytics-script nonce="@Context.GetCspNonce()" />
   ```

   The tag renders nothing in preview mode or when analytics is disabled. The `nonce` attribute is
   optional.
3. Build the client in `Client/` (`yarn build`). This writes the backoffice bundle to
   `wwwroot/App_Plugins/ShorthandUmbracoAnalytics` and the tracker to `Resources/tracker.js`, which is
   embedded in the assembly.

The backoffice gets an **Analytics** dashboard in the Content section and an **Analytics** tab on
documents. Both need access to the Content section. The dashboard also has an "Ignore my visits in this
browser" toggle, which sets `sua_ignore` in local storage; the tracker honours it.

## Configuration

All settings live in the `UmbracoAnalytics` section of `appsettings.json`:

| Setting | Default | Description |
|---|---|---|
| `Enabled` | `true` | Turns collection off. The tag helper renders nothing and the endpoint returns 404. |
| `EndpointBasePath` | `/_sua` | Base path for the tracker script (`/s.js`) and the event endpoint (`/e`). A neutral name keeps ad blockers from blocking it. |
| `ClientIpHeaders` | `["CF-Connecting-IP", "X-Forwarded-For"]` | Headers checked, in order, for the client IP. The first value of a comma-separated list is used. The connection's remote address is the last fallback. |
| `CountryHeader` | `CF-IPCountry` | Header with an ISO country code. Set it to an empty string to skip countries. |
| `TimeZone` | `UTC` | IANA time zone for day boundaries: salts, daily figures and report buckets. |
| `SessionTimeout` | `00:30:00` | Inactivity after which a new session starts. |
| `MaxEngagementPerEvent` | `00:30:00` | Cap on the engaged time a single event can add. |
| `RetentionDays` | `null` | When set, sessions and page views older than this many days are deleted. |

```json
"UmbracoAnalytics": {
  "TimeZone": "Europe/Stockholm",
  "RetentionDays": 730
}
```

Only trust the IP headers your hosting actually sets. A visitor who spoofs one only changes their own
hash, so the worst case is a skewed count, not a privacy leak.

## Development

- `yarn build`: builds the backoffice bundle and the tracker.
- `yarn watch`: rebuilds the backoffice bundle on change. The AppHost runs this.
- `yarn test`: runs the Vitest suite for the tracker and the shared helpers.
- Migrations: `dotnet ef migrations add <Name> --project src/Shorthand.UmbracoAnalytics --context AnalyticsDbContext --output-dir Data/Migrations/SqlServer`

The Management API is documented as its own OpenAPI document,
`/umbraco/openapi/shorthand-umbraco-analytics.json`. The backoffice uses a small hand-written client in
`Client/src/api`; a generated hey-api client could replace it once that needs to grow.
