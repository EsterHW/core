using System.Text.Json;

namespace core.Middlewares
{
    /// <summary>
    /// Middleware גלובלי לטיפול בשגיאות לא-מטופלות.
    /// <para>
    /// עוטף את כל צינור הבקשות: כל חריגה שלא נתפסה במורד הזרם מגיעה לכאן,
    /// נרשמת ללוג, והלקוח מקבל תגובת JSON נקייה (500) <b>בלי</b> stack trace
    /// או פרטים פנימיים — כדי לא לחשוף מידע לתוקף.
    /// </para>
    /// <para>
    /// רשום ראשון ב-<c>Program.cs</c>, כדי שיכסה גם את ה-middlewares שמרימים
    /// שגיאות (כמו <c>StoryClosedMiddleware</c>).
    /// </para>
    /// </summary>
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

        /// <summary>מריץ את המשך הצינור; אם משהו נזרק — מחזיר תגובת שגיאה ידידותית.</summary>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // 1. רישום מלא ביומן (כולל stack trace) — למפתחים, לא ללקוח
                _logger.LogError(
                    ex,
                    "Unhandled exception for {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);

                // 2. אם התגובה כבר החלה להישלח — אי אפשר לשנות סטטוס או גוף.
                //    הפתרון היחיד הוא לזרוק חזרה, ולסמוך על שרת/מסגרת מעלה.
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
