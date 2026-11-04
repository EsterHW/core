using System.Text.Json;

namespace core.Middlewares
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(
            RequestDelegate next,
            ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // 1. רישום ביומן — עם כל הפרטים (stack trace וכו')
                _logger.LogError(
                    ex,
                    "Unhandled exception for {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                // 2. אם התגובה כבר החלה להישלח — אי אפשר לשנות סטטוס או גוף
                if (context.Response.HasStarted)
                {
                    _logger.LogWarning(
                        "Response already started; cannot write error JSON. Re-throwing.");
                    throw;
                }

                // 3. ניקוי התגובה כדי שנוכל לכתוב תגובת שגיאה נקייה
                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                context.Response.ContentType = "application/json; charset=utf-8";

                // 4. גוף התגובה — בלי שום מידע פנימי
                var body = new
                {
                    error = "An unexpected error occurred.",
                    status = 500
                };

                await context.Response.WriteAsync(
                    JsonSerializer.Serialize(body));
            }
        }
    }
}
