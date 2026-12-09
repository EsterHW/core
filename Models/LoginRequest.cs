namespace core.Models;

/// <summary>
/// גוף בקשה של <c>POST /Auth/Login</c>.
/// ASP.NET Core ממפה את גוף ה-JSON לשדות האלה אוטומטית (<c>[FromBody]</c>).
/// </summary>
public class LoginRequest
{
    /// <summary>שם המשתמש — מושווה ללא תלות באותיות גדולות/קטנות.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// הסיסמה כפי שהוקלדה. <b>אינה נשמרת</b> בשום מקום — היא עוברת רק
    /// לבדיקת <see cref="Services.PasswordHasher.Verify"/> מול הגיבוב.
    /// </summary>
    public string Password { get; set; } = string.Empty;
}
