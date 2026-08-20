var builder = WebApplication.CreateBuilder(args);

// 1. Добавляем политику CORS
builder.Services.AddCors(options => {
    options.AddPolicy("AllowNextJS",
        policy => {
            policy.WithOrigins("http://localhost:3000") // Адрес вашего приложения Next.js
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// 2. Включаем CORS (обязательно ДО app.MapControllers() или UseAuthorization())
app.UseCors("AllowNextJS");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

//
// API
//

app.MapGet("/aaa", () => {
    return 12;
})
.WithName("AAA");

app.MapGet("/bbb", () => {
    return 13;
})
.WithName("BBB");

app.MapGet("/servertime", () => {
    // на клиенте будет вызван res.json(), поэтому делаем ответ в виде JSON
    var data = new { Name = "Алексей", IsActive = true, ServerTime = DateTime.Now.ToLongTimeString() };
    return Results.Ok(data); // Возвращает статус 200 OK и JSON
})
.WithName("Servertime");

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
