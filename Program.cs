
using core.Middlewares;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<ExceptionMiddleware>();   // הכי חיצוני
app.UseMiddleware<StoryClosedMiddleware>(); // פנימי


app.MapControllers();
app.MapGet("/", () => "Hello World!");

app.Run();
