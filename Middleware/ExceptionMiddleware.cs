
using System.Text.Json;

namespace core.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger)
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
        _logger.LogError(ex, "An unexpected error occurred.");

        // אם התגובה כבר החלה להישלח ללקוח - אי אפשר לשנות שום דבר בה
        if (context.Response.HasStarted)
        {
            _logger.LogWarning("Response already started; cannot write error JSON.");
            throw; // חובה! השארת ה-exception מאפשרת ל-Kestrel לסגור את החיבור
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        var response = new
        {
            statusCode = context.Response.StatusCode,
            message = "An unexpected server error occurred."
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}

    }
}
