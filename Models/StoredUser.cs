namespace core.Models;

/// <summary>
/// משתמש ברשימת ההרשאות (<c>Data/users.json</c>).
/// <para>
/// <b>אין שדה "סיסמה"</b> — רק <see cref="PasswordHash"/>.
/// כך גם אם הקובץ נחשף, לא ניתן לשחזר את הסיסמה המקורית.
/// </para>
/// </summary>
public class StoredUser
{
    /// <summary>מזהה ייחודי (למשל <c>user-1</c>) — משמש את <c>Admin/IssueBadge</c>.</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>שם המשתמש להתחברות.</summary>
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// גיבוב PBKDF2 של הסיסמה בפורמט <c>base64(salt).base64(hash)</c>.
    /// נוצר על ידי <see cref="Services.PasswordHasher.Hash"/>.
    /// </summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>תפקיד: <c>Admin</c> (מנהל החנות) או <c>Employee</c> (עובד).</summary>
    public string Role { get; set; } = "Employee";

    /// <summary>רמת הרשאה: 1 = מכירה, 2 = ניהול.</summary>
    public int ClearanceLevel { get; set; }
}
