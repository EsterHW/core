namespace core.Middlewares
{
    public class StoryClosedMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly bool _isClosed;

        public StoryClosedMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            // נטען פעם אחת בזמן יצירת ה-middleware
            _isClosed = config.GetValue<bool>("theStoryClosed");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (_isClosed)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "text/plain; charset=utf-8";
                await context.Response.WriteAsync("The story is closed. Please come back later.");
                return; // short-circuit — _next לא נקרא
            }

            await _next(context);
        }
    }
}
