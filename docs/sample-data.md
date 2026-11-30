# Sample blog posts

The repository includes 62 fictional programming posts with overlapping topics,
tags and a few code examples. To import them into an installed **local** site,
start Umbraco and create and publish a Blog Index. Copy its GUID from the
backoffice. The importer uses the authenticated Management API, creates and
publishes missing samples, and leaves existing samples untouched. It does not
run automatically and refuses non-local or non-HTTPS URLs. It requires Node.js
18 or later.

Sign in to the local backoffice, open browser developer tools, and inspect an
authenticated request to `/umbraco/management/api/v1/`. Copy the bearer token
(without the `Bearer ` prefix) and the request's `Cookie` header into the
following **temporary environment variables**. Treat both as credentials:
never commit, share or print them. The account needs permission to create and
publish posts under the selected Blog Index.

Node must trust the site's development certificate. If necessary, export the
public certificate to a new local file with `dotnet dev-certs https --export-path
<path-to-cert.pem> --format PEM` and set `NODE_EXTRA_CA_CERTS` to that path.
Then run from the repository root in PowerShell:

```powershell
$env:UMBRACO_SAMPLE_TOKEN = '<bearer-token>'
$env:UMBRACO_SAMPLE_COOKIE = '<request-cookie-header>'
$env:NODE_EXTRA_CA_CERTS = '<path-to-cert.pem>'
node scripts\import-sample-posts.mjs https://localhost:44363 '<blog-index-guid>'
Remove-Item Env:\UMBRACO_SAMPLE_TOKEN, Env:\UMBRACO_SAMPLE_COOKIE
```

The import checks for key collisions and drafts before creating anything.
If a create or publish fails, inspect the reported item in the backoffice before
retrying; publishing can leave a draft. Existing posts are never updated or
deleted. Repeating the command after a successful import skips all samples.
