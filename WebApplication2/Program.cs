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

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseHttpsRedirection();

app.MapGet("/weatherforecast", async (AppDbContext db) =>
{
    var list = await db.WeatherForecasts.OrderBy(w => w.Date).ToListAsync();
    return Results.Ok(list);
}).WithName("GetWeatherForecast");

app.MapDelete("/weatherforecast/{id}", async (AppDbContext db, int id) =>
{
    var forecast = await db.WeatherForecasts.FindAsync(id);
    if (forecast is null)
    {
        return Results.NotFound();
    }

    db.WeatherForecasts.Remove(forecast);
    await db.SaveChangesAsync();

    return Results.Ok();
}).WithName("DeleteWeatherForecast");

app.MapPost("/weatherforecast", async (AppDbContext db) =>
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
    await db.SaveChangesAsync();
    return Results.Ok();
}).WithName("CreateWeatherForecast");



app.Run();

