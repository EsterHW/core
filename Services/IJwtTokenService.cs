using System.Security.Claims;

namespace core.Services;

/// <summary>
/// חוזה יצירת טוקן JWT ופרמטרי האימות שלו.
/// </summary>
/// <remarks>
/// ה-<c>Controller</c> תלוי בממשק הזה בלבד. למטרות בדיקה (unit test) אפשר להחליף
/// אותו במימוש מדומה בלי לגעת ב-JWT אמיתי.
/// </remarks>
public interface IJwtTokenService
{
    /// <summary>בונה טוקן חתום (HMAC-SHA256) עבור רשימת ה-claims הנתונה.</summary>
    /// <param name="claims">ההצהרות שייכנסו ל-Payload (תפקיד, רמת הרשאה, שם...).</param>
    /// <returns>מחרוזת JWT מוכנה לשימוש בכותרת Authorization.</returns>
    string CreateToken(IEnumerable<Claim> claims);

    /// <summary>
    /// פרמטרי האימות שבהם משתמש ה-middleware של JwtBearer בכל בקשה.
    /// חייבים להיות מבוססים על אותן הגדרות שבהן נוצר הטוקן — אחרת הטוקן יידחה.
    /// </summary>
    Microsoft.IdentityModel.Tokens.TokenValidationParameters GetValidationParameters();
}
