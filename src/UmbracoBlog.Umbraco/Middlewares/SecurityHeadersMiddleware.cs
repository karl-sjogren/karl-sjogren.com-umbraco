namespace UmbracoBlog.Umbraco.Middlewares;

public class SecurityHeadersMiddleware {
    private readonly RequestDelegate _next;

    public SecurityHeadersMiddleware(RequestDelegate next) {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context) {
        context.Response.Headers.TryAdd("X-Frame-Options", "SAMEORIGIN");
        context.Response.Headers.TryAdd("X-XSS-Protection", "1; mode=block");
        context.Response.Headers.TryAdd("X-Content-Type-Options", "nosniff");
        context.Response.Headers.TryAdd("Referrer-Policy", "no-referrer-when-downgrade");

        var hostingEnvironment = context.RequestServices.GetRequiredService<IWebHostEnvironment>();
        if(!hostingEnvironment.IsDevelopment()) {
            context.Response.Headers.TryAdd("Content-Security-Policy", "default-src https:;");
        }

        await _next(context);
    }
}

public static class SecurityHeadersMiddlewareExtensions {
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder builder) {
        return builder.UseMiddleware<SecurityHeadersMiddleware>();
    }
}
