using Xunit;
using WebApplication2.Models;

namespace WebApplication2.Tests
{
    public class WeatherForecastDataTests
    {
        [Fact]
        public void WeatherForecast_Collection_Should_Support_Multiple_Items()
        {
            // Arrange
            var forecasts = new[]
            {
                new WeatherForecast { Date = DateTime.Now, TemperatureC = 15, Summary = "Cool" },
                new WeatherForecast { Date = DateTime.Now.AddDays(1), TemperatureC = 20, Summary = "Mild" },
                new WeatherForecast { Date = DateTime.Now.AddDays(2), TemperatureC = 25, Summary = "Warm" }
            };

            // Act & Assert
            Assert.NotEmpty(forecasts);
            Assert.Equal(3, forecasts.Length);
            Assert.All(forecasts, forecast => Assert.NotNull(forecast.Summary));
        }

        [Fact]
        public void WeatherForecast_Should_Have_Valid_Summary()
        {
            // Arrange
            var validSummaries = new[] { "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching" };
            var forecast = new WeatherForecast { Summary = "Warm" };

            // Act & Assert
            Assert.Contains(forecast.Summary, validSummaries);
        }

        [Fact]
        public void WeatherForecast_Extreme_Cold_Should_Have_Correct_Fahrenheit()
        {
            // Arrange
            var forecast = new WeatherForecast { TemperatureC = -40 };

            // Act
            var fahrenheit = forecast.TemperatureF;

            // Assert
            Assert.True(fahrenheit < 0, "Extreme cold should result in negative Fahrenheit");
            Assert.Equal(-39, fahrenheit);
        }

        [Fact]
        public void WeatherForecast_Should_Have_Past_Or_Future_Date()
        {
            // Arrange
            var forecast = new WeatherForecast { Date = DateTime.Now.AddDays(5) };

            // Act & Assert
            Assert.NotEqual(default, forecast.Date);
            Assert.IsType<DateTime>(forecast.Date);
        }

        [Theory]
        [MemberData(nameof(GetWeatherForecastData))]
        public void WeatherForecast_Multiple_Instances_Should_Be_Independent(int tempC, string summary)
        {
            // Arrange & Act
            var forecast = new WeatherForecast { TemperatureC = tempC, Summary = summary };

            // Assert
            Assert.Equal(tempC, forecast.TemperatureC);
            Assert.Equal(summary, forecast.Summary);
        }

        public static TheoryData<int, string> GetWeatherForecastData()
        {
            return new TheoryData<int, string>
            {
                { -10, "Freezing" },
                { 5, "Chilly" },
                { 20, "Mild" },
                { 35, "Hot" }
            };
        }
    }
}
