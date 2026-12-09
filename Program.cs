using core.Middlewares;
using core.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<IJewerlyStoreService, JewerlyStoreService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ⬇️ הראשון — עוטף את כל מה שאחריו
app.UseErrorHandling();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ⬇️ היו קיימים — עכשיו פנימיים יותר

app.UseMiddleware<StoryClosedMiddleware>();

// הגשת קבצים סטטיים מתוך wwwroot + index.html כברירת מחדל בכתובת "/"
app.UseDefaultFiles();
app.UseStaticFiles();

app.MapControllers();
app.MapGet("/hello", () => "Hello World!");

app.Run();
