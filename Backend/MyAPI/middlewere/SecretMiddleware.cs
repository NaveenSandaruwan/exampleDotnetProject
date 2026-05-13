using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;

namespace MyAPI.Middleware
{
    public class SecretMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SecretMiddleware> _logger;
        private readonly string _expectedSecret;

        public SecretMiddleware(
            RequestDelegate next,
            ILogger<SecretMiddleware> logger,
            IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _expectedSecret = configuration["Security:SecretKey"] ?? "xyz";
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Path.StartsWithSegments("/api/login") &&
                (context.Request.Path.StartsWithSegments("/api/student") ||
                 context.Request.Path.StartsWithSegments("/api/teacher")))
            {
                if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
                {
                    _logger.LogWarning("Unauthorized request for {Path}", context.Request.Path);
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = "Missing Authorization header."
                    });
                    return;
                }

                var value = authHeader.ToString();
                const string prefix = "Bearer ";

                if (!value.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
                    value[prefix.Length..] != _expectedSecret)
                {
                    _logger.LogWarning("Invalid token for {Path}", context.Request.Path);
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = "Invalid token."
                    });
                    return;
                }
            }

            await _next(context);
        }
    }
}
