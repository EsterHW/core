namespace core.Services;

/// <summary>
/// הגדרות חתימת ה-JWT. נקראות מסעיף <c>"Jwt"</c> ב-appsettings דרך
/// <c>builder.Services.Configure&lt;JwtSettings&gt;(...)</c>.
/// </summary>
/// <remarks>
/// <b>הערה אבטחתית:</b> <see cref="Key"/> הוא הסוד של המערכת. אף פעם לא שומרים
/// מפתח אמיתי בקוד או ב-git; בפרודקשן הוא מגיע מ-Secret Manager
/// (Azure Key Vault / user-secrets / משתנה סביבה).
/// </remarks>
public class JwtSettings
{
    /// <summary>שם הסעיף ב-appsettings, כדי לא לחזור על המחרוזת "Jwt".</summary>
    public const string SectionName = "Jwt";

    /// <summary>מי הנפיק את הטוקן (<c>iss</c>).</summary>
    public string Issuer { get; set; } = "https://jewelry-demo.example.com";

    /// <summary>למי מיועד הטוקן (<c>aud</c>). בדרך כלל אותו ערך כמו ה-Issuer.</summary>
    public string Audience { get; set; } = "https://jewelry-demo.example.com";

    /// <summary>
    /// מפתח סימטרי לחתימה (HMAC-SHA256).
    /// חייב להיות באורך <b>לפחות 32 תווים</b> — אחרת <see cref="JwtTokenService"/>
    /// זורק חריגה בזמן עלייה, כדי למנוע מפתח חלש בשקט.
    /// </summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>תוקף הטוקן בימים, מהרגע שהונפק (<c>exp</c>).</summary>
    public int ExpiryDays { get; set; } = 1;
}
