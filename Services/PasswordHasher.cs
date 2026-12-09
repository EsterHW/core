using System.Security.Cryptography;

namespace core.Services;

/// <summary>
/// גיבוב ואימות סיסמאות ב-<b>PBKDF2</b> (HMAC-SHA256).
/// <para>
/// פורמט הערך השמור: <c>base64(salt).base64(hash)</c> — המלח נשמר יחד עם הגיבוב,
/// ולא בסוד, מכיוון שהוא נועד בדיוק למטרה זו.
/// </para>
/// <para>
/// <b>למה PBKDF2 ולא SHA256 פשוט?</b> SHA256 מהיר מדי — תוקף יכול לנסות מיליארדים
/// של סיסמאות בשנייה. PBKDF2 מכוון להיות <i>איטי במכוון</i> (איטרציות רבות),
/// כך שכל ניסוי עולה מיליון פעמים יותר זמן.
/// </para>
/// </summary>
public static class PasswordHasher
{
    /// <summary>גודל המלח בבתים (128 ביט) — מספיק כדי להבטיח מלח ייחודי בכל גיבוב.</summary>
    private const int SaltSize = 16;

    /// <summary>גודל הגיבוב בבתים (256 ביט) — תואם לפלט HMAC-SHA256.</summary>
    private const int KeySize = 32;

    /// <summary>מספר סבבי ההאטה. גבוה = חזק יותר, אך איטי יותר בזמן התחברות.</summary>
    private const int Iterations = 100_000;

    /// <summary>
    /// מחשב גיבוב של סיסמה. כל קריאה מייצרת מלח אקראי חדש,
    /// כך ששתי סיסמאות זהות יקבלו גיבובים שונים.
    /// </summary>
    /// <param name="password">הסיסמה בטקסט גלוי (לא נשמרת).</param>
    /// <returns>מחרוזת <c>base64(salt).base64(hash)</c> לשמירה ב-<see cref="Models.StoredUser.PasswordHash"/>.</returns>
    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);

        return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    /// <summary>
    /// מאמת סיסמה מול גיבוב שמור.
    /// </summary>
    /// <param name="password">הסיסמה שהוקלדה.</param>
    /// <param name="storedValue">הערך מ-<see cref="Hash"/>.</param>
    /// <returns><c>true</c> אם הסיסמה מתאימה; <c>false</c> בכל מקרה אחר
    /// (כולל קלט פגום — בלי לזרוק חריגה).</returns>
    /// <remarks>
    /// ההשוואה נעשית ב-<see cref="CryptographicOperations.FixedTimeEquals"/> ולא ב-
    /// <c>==</c>. השוואת מחרוזות עוצרת בתו הראשון השונה, וזמן הביצוע מדליף כמה
    /// תווים נכונים (Timing attack). <c>FixedTimeEquals</c> עובר תמיד על כל הבתים.
    /// </remarks>
    public static bool Verify(string password, string storedValue)
    {
        var parts = storedValue.Split('.');
        if (parts.Length != 2)
            return false;

        byte[] salt, expectedHash;
        try
        {
            salt = Convert.FromBase64String(parts[0]);
            expectedHash = Convert.FromBase64String(parts[1]);
        }
        catch (FormatException)
        {
            // ערך פגום בקובץ — לא מפילים את השרת, פשוט "לא תואם"
            return false;
        }

        var actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password, salt, Iterations, HashAlgorithmName.SHA256, expectedHash.Length);

        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}
