using System.Text.Json;
using core.Models;

namespace core.Services;

/// <summary>
/// מימוש <see cref="IUserService"/> שקורא את המשתמשים מ-<c>Data/users.json</c>.
/// <para>
/// הרשימה נטענת לזיכרון פעם אחת בזמן עלייה (Singleton) ונשמרת במילון
/// <c>username → StoredUser</c>, כך שכל חיפוש הוא O(1).
/// </para>
/// <para>
/// להנפקת קובץ ראשוני עם סיסמאות מגובבות: <c>dotnet run -- --seed-users</c>
/// (ממומש ב-<c>Program.cs</c>).
/// </para>
/// </summary>
public class UserService : IUserService
{
    /// <summary>אפשרויות JSON — מקבלות גם <c>id</c> וגם <c>Id</c> (ללא תלות באותיות).</summary>
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    /// <summary>
    /// גיבוב "דמה" (עם עלות זהה, 100k איטרציות) שנועד להריץ אימות מולו כשהמשתמש
    /// לא קיים. נוצר פעם אחת בזמן טעינת המחלקה.
    /// </summary>
    private static readonly string DummyHash = PasswordHasher.Hash("placeholder-password");

    private readonly Dictionary<string, StoredUser> _byUsername;

    /// <summary>
    /// טוען את <c>Data/users.json</c> ובונה אטלס חיפוש.
    /// </summary>
    /// <exception cref="FileNotFoundException">
    /// אם הקובץ חסר — עם הנחיה להריץ <c>--seed-users</c>. עדיף כשל ברור בעלייה
    /// מאשר "אין משתמשים" מסתורי בזמן התחברות.
    /// </exception>
    public UserService()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "users.json");

        if (!File.Exists(filePath))
            throw new FileNotFoundException(
                $"User file not found at '{filePath}'. Run 'dotnet run -- --seed-users' to create it.",
                filePath);

        var json = File.ReadAllText(filePath);
        var users = JsonSerializer.Deserialize<List<StoredUser>>(json, JsonOptions) ?? new();

        // השוואת שמות משתמש אינה תלוית אותיות גדולות/קטנות
        _byUsername = users.ToDictionary(u => u.Username, StringComparer.OrdinalIgnoreCase);
    }

    /// <inheritdoc/>
    /// <remarks>
    /// <b>מניעת דליפת זמן:</b> גם כאשר אין משתמש עם השם הזה, מריצים בדיקה מול
    /// <see cref="DummyHash"/>. אחרת השהייה של ~80ms הייתה מגלה שהשם קיים
    /// (User Enumeration attack) — מה שנותן לתוקף לדעת באילו שמות להתמקד.
    /// </remarks>
    public StoredUser? Authenticate(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return null;

        if (!_byUsername.TryGetValue(username, out var user))
        {
            PasswordHasher.Verify(password, DummyHash);
            return null;
        }

        return PasswordHasher.Verify(password, user.PasswordHash) ? user : null;
    }

    /// <inheritdoc/>
    public StoredUser? GetById(string id) =>
        _byUsername.Values.FirstOrDefault(u => u.Id == id);
}
