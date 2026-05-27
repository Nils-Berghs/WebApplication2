using Xunit;
using WebApplication2.Models;

namespace WebApplication2.Tests
{
    public class WeatherForecastTests
    {
        [Fact]
        public void WeatherForecast_Should_Have_Required_Properties()
        {
            // Arrange
            var forecast = new WeatherForecast
            {
                Date = new DateTime(2024, 1, 1),
                TemperatureC = 25,
                Summary = "Warm"
            };

            // Act & Assert
            Assert.NotNull(forecast);
            Assert.Equal(new DateTime(2024, 1, 1), forecast.Date);
            Assert.Equal(25, forecast.TemperatureC);
            Assert.Equal("Warm", forecast.Summary);
        }

        [Theory]
        [InlineData(-20)]
        [InlineData(0)]
        [InlineData(25)]
        [InlineData(55)]
        public void WeatherForecast_Should_Accept_Various_Temperatures(int tempC)
        {
            // Arrange & Act
            var forecast = new WeatherForecast { TemperatureC = tempC };

            // Assert
            Assert.Equal(tempC, forecast.TemperatureC);
        }

        [Fact]
        public void WeatherForecast_Temperature_Fahrenheit_Should_Convert_Correctly()
        {
            // Arrange
            var forecast = new WeatherForecast { TemperatureC = 0 };

            // Act
            var tempF = forecast.TemperatureF;

            // Assert
            Assert.Equal(32, tempF);
        }

        [Theory]
        [InlineData(0, 32)]
        [InlineData(10, 49)]
        [InlineData(20, 67)]
        public void WeatherForecast_Celsius_To_Fahrenheit_Conversion_Should_Be_Accurate(int celsius, int expectedFahrenheit)
        {
            // Arrange
            var forecast = new WeatherForecast { TemperatureC = celsius };

            // Act
            var result = forecast.TemperatureF;

            // Assert
            Assert.Equal(expectedFahrenheit, result);
        }
    }
}
