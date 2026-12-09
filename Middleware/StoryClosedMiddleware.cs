namespace core.Middlewares
{
    /// <summary>
    /// Middleware "החנות סגורה": כשהמפתח <c>theStoryClosed</c> ב-appsettings
    /// הוא <c>true</c> — כל בקשה מחזירה 503 מיד, בלי לעבור הלאה.
    /// <para>
    /// משמש כשסתום-סגירה בדמו (למשל להדגים "תחזוקה"), בלי לשנות controller.
    /// שימו לב: הוא גם חוסם את קבצי ה-wwwroot — כלומר גם הדפדפן יראה הודעת שגיאה.
    /// </para>
    /// </summary>
    public class StoryClosedMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly bool _isClosed;

        public StoryClosedMiddleware(RequestDelegate next, IConfiguration config)
        {
            _next = next;
            // נקרא פעם אחת בזמן יצירת ה-middleware (ולא בכל בקשה) — ביצועים
            _isClosed = config.GetValue<bool>("theStoryClosed");
        }

        /// <summary>
        /// אם החנות סגורה — כותב 503 ו"עוצר" את הצינור (short-circuit).
        /// אחרת — מעביר הלאה.
        /// </summary>
        public async Task InvokeAsync(HttpContext context)
        {
            if (_isClosed)
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                context.Response.ContentType = "text/plain; charset=utf-8";
                await context.Response.WriteAsync("The story is closed. Please come back later.");
                return; // _next לא נקרא — הבקשה לא ממשיכה
            }

            await _next(context);
        }
    }
}
