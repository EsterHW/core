namespace core.Middlewares
{
    /// <summary>
    /// הרחבת <see cref="IApplicationBuilder"/> כדי לרשום את
    /// <see cref="ErrorHandlingMiddleware"/> בצורה קריאה:
    /// <c>app.UseErrorHandling()</c> במקום <c>app.UseMiddleware&lt;ErrorHandlingMiddleware&gt;()</c>.
    /// </summary>
    public static class ErrorHandlingMiddlewareExtensions
    {
        /// <summary>מוסיף את טיפול-השגיאות הגלובלי לצינור הבקשות.</summary>
        public static IApplicationBuilder UseErrorHandling(
            this IApplicationBuilder app)
        {
            return app.UseMiddleware<ErrorHandlingMiddleware>();
        }
    }
}
