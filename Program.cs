using core.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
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

app.MapControllers();
app.MapGet("/", () => "Hello World!");

app.Run();
