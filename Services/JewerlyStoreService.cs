using System.Text.Json;

namespace core.Services;

public class JewerlyStoreService : IJewerlyStoreService
{
    private readonly List<JewerlyStore> _jewelry;
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    // נעילה למניעת תנאי מרוץ כשכמה בקשות ניגשות לרשימה במקביל
    private readonly object _lock = new();

    public JewerlyStoreService()
    {
        // משתמשים בתיקיית הבנייה (bin) ולא בתיקיית הפרויקט, כדי שקריאה וכתיבה
        // יהיו תמיד לאותו קובץ — ולא ייווצרו שני עותקים מתפצלים
        _filePath = Path.Combine(AppContext.BaseDirectory, "Data", "jewerly.json");

        if (File.Exists(_filePath))
        {
            var json = File.ReadAllText(_filePath);
            _jewelry = JsonSerializer.Deserialize<List<JewerlyStore>>(json, _jsonOptions) ?? new();
        }
        else
        {
            _jewelry = new();
        }
    }

    // מחזיר את מזהה הפנוי הבא — גבוה ביותר הקיים + 1, כדי לא ליצור כפילות אחרי מחיקה
    private int GetNextId() => _jewelry.Count == 0 ? 1 : _jewelry.Max(x => x.Id) + 1;

    // שמירה לקובץ — נקרא תמיד מתוך lock
    private void SaveToFile()
    {
        // כותבים לקובץ זמני ואז מחליפים — כדי שלא יישאר קובץ חצי-כתוב אם התהליך נופל
        var tempPath = _filePath + ".tmp";
        File.WriteAllText(tempPath, JsonSerializer.Serialize(_jewelry, _jsonOptions));
        File.Move(tempPath, _filePath, overwrite: true);
    }

    public IEnumerable<JewerlyStore> GetAll()
    {
        lock (_lock)
        {
            // מחזיר עותק — הקורא לא יכול לשנות את הרשימה הפנימית
            return _jewelry.ToList();
        }
    }

    public JewerlyStore? GetById(int id)
    {
        lock (_lock)
        {
            return _jewelry.FirstOrDefault(x => x.Id == id);
        }
    }

    public JewerlyStore Add(JewerlyStore item)
    {
        lock (_lock)
        {
            item.Id = GetNextId();
            _jewelry.Add(item);
            SaveToFile();
            return item;
        }
    }

    public JewerlyStore? Update(int id, JewerlyStore updatedItem)
    {
        lock (_lock)
        {
            var item = _jewelry.FirstOrDefault(x => x.Id == id);
            if (item == null)
                return null;

            item.Price = updatedItem.Price;
            item.Summary = updatedItem.Summary;
            SaveToFile();
            return item;
        }
    }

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
