using Microsoft.EntityFrameworkCore;
using WebApplication2.Data;
using WebApplication2.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));


// Add this:
builder.Logging.ClearProviders();
builder.Logging.AddConsole();

var app = builder.Build();

// Ensure database is created and seed sample data
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var created = db.Database.EnsureCreated();
        Console.WriteLine($"EnsureCreated result: {created}");

        if (!db.WeatherForecasts.Any())
        {
            var summaries = new[]
            {
                "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
            };

            var items = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = summaries[Random.Shared.Next(summaries.Length)]
            }).ToArray();

            db.WeatherForecasts.AddRange(items);
            db.SaveChanges();
        }
    }
    catch(Exception e)
    {
        Console.WriteLine($"Exception: {e.Message}");
    }
}

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.MapGet("/weatherforecast", async (AppDbContext db) =>
{
    var list = await db.WeatherForecasts.OrderBy(w => w.Date).ToListAsync();
    return Results.Ok(list);
}).WithName("GetWeatherForecast");

app.MapPost("/weatherforecast", async (AppDbContext db, WeatherForecast forecast) =>
{
    db.WeatherForecasts.Add(forecast);
    await db.SaveChangesAsync();
    return Results.Created($"/weatherforecast/{forecast.Id}", forecast);
}).WithName("CreateWeatherForecast");

app.Run();

