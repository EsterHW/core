namespace core;

/// <summary>
/// תכשיט בקטלוג החנות. זה המודל שנשמר ב-<c>Data/jewerly.json</c>
/// ומוחזר/מתקבל בכל פעולות ה-CRUD של <see cref="Controllers.JewerlyStoreController"/>.
/// </summary>
public class JewerlyStore
{
    /// <summary>
    /// מזהה ייחודי. מוקצה אוטומטית על ידי <see cref="Services.JewerlyStoreService"/>
    /// (המזהה הגבוה ביותר + 1) — ערך שנשלח מהלקוח מתעלם.
    /// </summary>
    public int Id { get; set; }

    /// <summary>מחיר התכשיט בשקלים (מספר שלם, לא שלילי).</summary>
    public int Price { get; set; }

    /// <summary>
    /// תיאור חופשי של התכשיט (למשל: סוג החומר או הערה).
    /// אופציונלי — ערך <c>null</c> מותר, וה-frontend מציג מחרוזת ריקה.
    /// </summary>
    public string? Summary { get; set; }
}
