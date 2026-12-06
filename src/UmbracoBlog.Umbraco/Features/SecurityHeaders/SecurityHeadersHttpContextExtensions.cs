namespace UmbracoBlog.Umbraco.Features.SecurityHeaders;

public static class SecurityHeadersHttpContextExtensions {
    private const string _nonceKey = "UmbracoBlog.CspNonce";

    extension(HttpContext context) {
        public string? GetCspNonce() =>
            context.Items.TryGetValue(_nonceKey, out var cspNonce) && cspNonce is string currentPage ? currentPage : null;

        public void SetCspNonce(string nonce) =>
            context.Items[_nonceKey] = nonce;
    }
}
