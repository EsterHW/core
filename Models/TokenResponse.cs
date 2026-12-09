namespace core.Models;

/// <summary>
/// תשובת התחברות/הנפקת כרטיס: טוקן JWT מוכן לשימוש
/// בכותרת <c>Authorization: Bearer {token}</c>.
/// </summary>
public class TokenResponse
{
    /// <summary>הטוקן החתום (שרשרת של שלושה חלקים מופרדים בנקודה).</summary>
    public string Token { get; set; } = string.Empty;
}
