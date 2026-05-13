namespace MyAPI.Middleware
{
    public class RequestValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Check for required headers
            if (context.Request.Method == "POST" || context.Request.Method == "PUT")
            {
                if (!context.Request.Headers.ContainsKey("Content-Type"))
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsJsonAsync(new
                    {
                        message = "Content-Type header is required"
                    });
                    return;
                }
            }

            await _next(context);
        }
    }
}
