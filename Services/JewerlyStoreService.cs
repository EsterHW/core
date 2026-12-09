using System.Text.Json;

namespace core.Services;

/// <summary>
/// מימוש <see cref="IJewerlyStoreService"/> באמצעות קובץ JSON מקומי.
/// <para>
/// הנתונים נטענים לזיכרון פעם אחת בזמן עלייה, וכל שינוי (Add/Update/Delete)
/// נכתב חזרה לקובץ <c>Data/jewerly.json</c>. הרשומה ב-DI היא
/// <c>Singleton</c>, ולכן אותה רשימה בזיכרון משמשת את כל הבקשות.
/// </para>
/// <para>
/// <b>בטיחות-חוטים:</b> כל גישה לרשימה נעשית תחת <c>lock</c>, כדי שאם שתי בקשות
/// יגיעו במקביל — האחת לא תקרא רשימה שנמצאת "באמצע" עדכון של השנייה.
/// </para>
/// <para>
/// <b>הערה לתרגול:</b> אחסון בקובץ מתאים לדמו. בפרודקשן (כמה מופעים של השרת)
/// הקובץ המקומי לא ישותף בין המכונות — יש להחליף את השירות הזה במימוש של DB
/// (כמו EF Core). שאר הקוד לא משתנה, כי הכול עובר דרך הממשק.
/// </para>
/// </summary>
public class JewerlyStoreService : IJewerlyStoreService
{
    /// <summary>הרשימה החיה שבזיכרון — מקור האמת של השירות בזמן ריצה.</summary>
    private readonly List<JewerlyStore> _jewelry;

    /// <summary>נתיב מוחלט לקובץ הנתונים (בתוך תיקיית הבנייה).</summary>
    private readonly string _filePath;

    /// <summary>
    /// אפשרויות ה-JSON.
    /// <list type="bullet">
    /// <item><c>PropertyNameCaseInsensitive</c> — ה-JSON יכול לכתוב <c>id</c> או <c>Id</c>.</item>
    /// <item><c>WriteIndented</c> — הקובץ נכתב קריא (עם רווחים והזחה).</item>
    /// </list>
    /// </summary>
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    /// <summary>
    /// אובייקט הנעילה. כיוון שכל הפעולות הן סינכרוניות ומהירות,
    /// <c>lock</c> פשוט מספיק — לא צריך <c>SemaphoreSlim</c> / <c>async</c>.
    /// </summary>
    private readonly object _lock = new();

    /// <summary>
    /// טוען את הנתונים מהקובץ.
    /// </summary>
    /// <remarks>
    /// <b>למה <c>AppContext.BaseDirectory</c> ולא נתיב יחסי?</b>
    /// נתיב יחסי תלוי בתיקיית העבודה של התהליך — בפיתוח היא "root", אבל בהרצה
    /// אחרת ייתכן שהיא אחרת. <c>BaseDirectory</c> היא תמיד תיקיית ה-DLL (bin), שם
    /// נמצא גם <c>Data/jewerly.json</c> שהועתק בבנייה (ראה <c>core.csproj</c>).
    /// כך קריאה וכתיבה תמיד פוגשות את אותו קובץ.
    /// </remarks>
    public JewerlyStoreService()
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "jewerly.json");

        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            // אם הקובץ ריק או "null" — מתחילים ברשימה ריקה ולא נופלים
            _jewelry = JsonSerializer.Deserialize<List<JewerlyStore>>(json, _jsonOptions) ?? new();
        }
        else
        {
            // קובץ חסר אינו שגיאה — מתחילים ריק והשירות יכול ליצור נתונים
            _jewelry = new();
        }
    }

    /// <summary>
    /// מחשב את המזהה הבא הפנוי.
    /// </summary>
    /// <remarks>
    /// לא משתמשים ב-<c>Count + 1</c>, כי אחרי מחיקה באמצע זה עלול ליצור מזהה כפול.
    /// למשל: יש 1,2,3 → מוחקים 2 → Count=2 → <c>2+1=3</c> — כפילות! לכן Max + 1.
    /// </remarks>
    private int GetNextId() => _jewelry.Count == 0 ? 1 : _jewelry.Max(x => x.Id) + 1;

    /// <summary>
    /// שומר את הרשימה לקובץ. <b>חייב</b> להיקרא מתוך <c>lock (_lock)</c>.
    /// </summary>
    /// <remarks>
    /// כתיבה אטומית: קודם כותבים ל-<c>.tmp</c> ואז <c>File.Move(overwrite: true)</c>.
    /// כך אם התהליך נופל באמצע הכתיבה — הקובץ המקורי נשאר שלם, ולא נוצר
    /// קובץ "חצי-כתוב" שכניסה הבאה לא תצליח לקרוא.
    /// </remarks>
    private void SaveToFile()
    {
        var tempPath = _filePath + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(_jewelry, _jsonOptions));
        File.Move(tempPath, _filePath, overwrite: true);
    }

    /// <inheritdoc/>
    public IEnumerable<JewerlyStore> GetAll()
    {
        lock (_lock)
        {
            // ToList() יוצר עותק — הקורא מקבל "תמונה" של הרגע,
            // ולא הפניה לרשימה הפנימית שיכולה להשתנות אחריו.
            return _jewelry.ToList();
        }
    }

    /// <inheritdoc/>
    public JewerlyStore? GetById(int id)
    {
        lock (_lock)
        {
            return _jewelry.FirstOrDefault(x => x.Id == id);
        }
    }

    /// <inheritdoc/>
    public JewerlyStore Add(JewerlyStore item)
    {
        lock (_lock)
        {
            item.Id = GetNextId();   // המזהה נקבע בשרת — לא מהלקוח
            _jewelry.Add(item);
            SaveToFile();
            return item;
        }
    }

    /// <inheritdoc/>
    public JewerlyStore? Update(int id, JewerlyStore updatedItem)
    {
        lock (_lock)
        {
            var item = _jewelry.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return null;

            // מעדכנים רק את השדות העסקיים — ה-Id נשאר כמו שהוא
            item.Price = updatedItem.Price;
            item.Summary = updatedItem.Summary;
            SaveToFile();
            return item;
        }
    }

    /// <inheritdoc/>
    public bool Delete(int id)
    {
        lock (_lock)
        {
            var item = _jewelry.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return false;

            _jewelry.Remove(item);
            SaveToFile();
            return true;
        }
    }
}
