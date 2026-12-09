using core.Models;

namespace core.Services;

/// <summary>
/// חוזה איתור ואימות משתמשים.
/// </summary>
/// <remarks>
/// מופרד מהמימוש (<see cref="UserService"/>) כדי שניתן יהיה להחליף את מקור
/// המשתמשים (קובץ / DB / Active Directory) בלי לגעת ב-controller.
/// </remarks>
public interface IUserService
{
    /// <summary>מאמת שם משתמש וסיסמה.</summary>
    /// <returns>
    /// את המשתמש אם הפרטים נכונים, או <c>null</c> אם השם לא קיים או הסיסמה שגויה.
    /// שני המצבים מחזירים אותה תוצאה — כדי לא לגלות איזה מהם היה נכון.
    /// </returns>
    StoredUser? Authenticate(string username, string password);

    /// <summary>שולף משתמש לפי המזהה שלו, או <c>null</c> אם לא נמצא.</summary>
    StoredUser? GetById(string id);
}
