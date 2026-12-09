namespace core.Models;

/// <summary>
/// גוף בקשה של <c>POST /Admin/IssueBadge</c> — עבור מי להנפיק כרטיס ובאיזו רמה.
/// </summary>
/// <remarks>
/// <b>למה אין כאן תפקיד?</b> התפקיד והמזהה נקבעים מהמשתמש המאומת
/// (<see cref="StoredUser"/>), לא מהבקשה. הבקשה רק בוחרת "למי" — כדי שלא ניתן
/// יהיה להנפיק כרטיס בתפקיד גבוה יותר מזה של העובד.
/// </remarks>
public class Employee
{
    /// <summary>המזהה של המשתמש ברשימת ההרשאות (<c>Data/users.json</c>).</summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// רמת הרשאה מבוקשת: 1 = מכירה, 2 = ניהול.
    /// ערך אחר מחזיר 400; ערך גבוה מרמת המשתמש המאומת נדחה על ידי ה-policy.
    /// </summary>
    public int ClearanceLevel { get; set; }
}
