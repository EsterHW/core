namespace core.Services;

/// <summary>
/// חוזה גישה לנתוני התכשיטים.
/// <para>
/// מופרד מהמימוש (<see cref="JewerlyStoreService"/>) כדי שה-controller יהיה תלוי
/// בממשק ולא בקובץ/DB מסוים — כך אפשר להחליף את מקור הנתונים (למשל ל-SQL)
/// בלי לגעת ב-controller.
/// </para>
/// </summary>
public interface IJewerlyStoreService
{
    /// <summary>מחזיר את כל התכשיטים. הרשימה היא עותק — שינוי בה לא משפיע על הנתונים.</summary>
    IEnumerable<JewerlyStore> GetAll();

    /// <summary>מחזיר תכשיט לפי מזהה, או <c>null</c> אם לא נמצא.</summary>
    JewerlyStore? GetById(int id);

    /// <summary>
    /// מוסיף תכשיט חדש. ה-<see cref="JewerlyStore.Id"/> שנשלח מתעלם — השירות מקצה
    /// מזהה חדש ומחזיר את התכשיט עם המזהה שהוקצה.
    /// </summary>
    JewerlyStore Add(JewerlyStore item);

    /// <summary>
    /// מעדכן מחיר ותיאור של תכשיט קיים לפי <paramref name="id"/>.
    /// מחזיר את התכשיט המעודכן, או <c>null</c> אם המזהה לא קיים.
    /// </summary>
    JewerlyStore? Update(int id, JewerlyStore updatedItem);

    /// <summary>מוחק תכשיט לפי מזהה. מחזיר <c>true</c> אם נמחק, <c>false</c> אם לא נמצא.</summary>
    bool Delete(int id);
}
