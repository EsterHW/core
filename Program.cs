using System.Text.Json;
using core.Controllers;
using core.Middlewares;
using core.Models;
using core.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

// ═══════════════════════════════════════════════════════════════════════════
//  Program.cs — נקודת הכניסה של האפליקציה (ASP.NET Core 9, minimal model)
//
//  שני שלבים עיקריים:
//  1. תצורת השירותים (builder.Services) — "מה זמין" למסגרת הלאה.
//  2. תצורת צינור הבקשות (app.Use...) — "מה קורה" בבקשה, ובאיזה סדר.
// ═══════════════════════════════════════════════════════════════════════════

var builder = WebApplication.CreateBuilder(args);

// ─── הגדרות JWT ───────────────────────────────────────────────────────────
// מגדירים את סעיף "Jwt" ב-appsettings כ-JwtSettings, ורושמים את השירות
// שיוצר/מאמת טוקנים. Singleton כי ההגדרות והמפתח קבועים.
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(JwtSettings.SectionName));
builder.Services.AddSingleton<IJwtTokenService, JwtTokenService>();

// ─── נתונים ───────────────────────────────────────────────────────────────
// שני השירותים מחזיקים מצב בזיכרון (רשימת תכשיטים, משתמשים) — לכן Singleton.
builder.Services.AddSingleton<IJewerlyStoreService, JewerlyStoreService>();
builder.Services.AddSingleton<IUserService, UserService>();

// ─── אימות והרשאות ───────────────────────────────────────────────────────
// 1. אימות: הסכמה היא JWT Bearer (קריאת הטוקן מכותרת Authorization).
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer();

// 2. פרמטרי האימות (iss/aud/מפתח) — נבנים דרך ה-DI מ-JwtTokenService,
//    כך שהם תמיד תואמים להגדרות מהן נוצר הטוקן. לא בונים container נוסף.
builder.Services
    .AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
    .Configure<IJwtTokenService>((options, tokenService) =>
    {
        options.RequireHttpsMetadata = false; // פיתוח בלבד — בפרודקשן: true
        options.TokenValidationParameters = tokenService.GetValidationParameters();
    });

// 3. הרשאות: policies שמבוססות על ה-claims. השמות והערכים כאן חייבים
//    להתאים ל-AuthController.RoleClaim / ClearanceClaim.
builder.Services.AddAuthorization(cfg =>
{
    cfg.AddPolicy("Admin", policy => policy.RequireClaim(AuthController.RoleClaim, "Admin"));
    cfg.AddPolicy("Employee", policy => policy.RequireClaim(AuthController.RoleClaim, "Admin", "Employee"));
    cfg.AddPolicy("ClearanceLevel1", policy => policy.RequireClaim(AuthController.ClearanceClaim, "1", "2"));
    cfg.AddPolicy("ClearanceLevel2", policy => policy.RequireClaim(AuthController.ClearanceClaim, "2"));
});

// ─── Controllers ──────────────────────────────────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// ─── Swagger ──────────────────────────────────────────────────────────────
// הגדרת "Bearer" כדי שיהיה כפתור Authorize בדף. Scheme=Http+bearer אומר
// ש-Swagger מוסיף את המילה "Bearer" בעצמו — מדביקים רק את הטוקן.
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Jewelry Store", Version = "v1" });

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste the JWT returned by /Auth/Login"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// ═══════════════════════════════════════════════════════════════════════════
//  כלי פיתוח: יצירת Data/users.json עם סיסמאות מגובבות
//  שימוש:  dotnet run -- --seed-users
//
//  הקובץ משמש כנתוני דמו. הריצו מחדש את הפקודה כדי לרענן את הסיסמאות — בכל
//  הרצה הן מגובבות מחדש עם מלח אקראי חדש.
// ═══════════════════════════════════════════════════════════════════════════
if (args.Contains("--seed-users"))
{
    var seedPath = Path.Combine(AppContext.BaseDirectory, "Data", "users.json");
    var demoUsers = new List<StoredUser>
    {
        new() { Id = "user-1", Username = "user1", Role = "Admin",    ClearanceLevel = 2,
                PasswordHash = PasswordHasher.Hash("Demo#1pass") },
        new() { Id = "user-2", Username = "user2", Role = "Employee", ClearanceLevel = 1,
                PasswordHash = PasswordHasher.Hash("Demo#2pass") }
    };

    File.WriteAllText(seedPath, JsonSerializer.Serialize(demoUsers, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine($"Seeded demo users to {seedPath}");
    return; // לא מפעילים את השרת — זו פקודת כלים
}

// ═══════════════════════════════════════════════════════════════════════════
//  צינור הבקשות — הסדר קובע!
//
//  בבוא בקשה, ה-middlewares רצים לפי הסדר הזה (מלמעלה למטה).
//  כלל זהב: Authentication (מי אתה?) חייב לבוא לפני Authorization (מה מותר לך?).
// ═══════════════════════════════════════════════════════════════════════════

// 1. שגיאות — ראשון, כדי לעטוף כל מה שאחריו. אם משהו זורק חריגה בהמשך,
//    ה-middleware הזה תופס ומחזיר 500 נקי (בלי stack trace).
app.UseErrorHandling();

// 2. Swagger — רק בסביבת פיתוח.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 3. "החנות סגורה" — אם theStoryClosed=true, עוצרים כאן ומחזירים 503.
app.UseMiddleware<StoryClosedMiddleware>();

// 4. קבצים סטטיים — index.html ו-login.html נמצאים ב-wwwroot.
app.UseDefaultFiles();
app.UseStaticFiles();

// 5. אימות ואחריו הרשאה. ה-middlewares האלה קוראים את הטוקן וממלאים את
//    HttpContext.User, ורק אחריהם [Authorize] יכול להחליט.
app.UseAuthentication();
app.UseAuthorization();

// 6. הפעלת ה-controllers וה-endpoint הקטן.
app.MapControllers();
app.MapGet("/hello", () => "Hello World!");

app.Run();
