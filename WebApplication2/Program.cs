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

