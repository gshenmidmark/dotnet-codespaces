using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace BackEnd.Tests;

public class WeatherForecastEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public WeatherForecastEndpointTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(_ => { });
    }

    [Fact]
    public async Task GetWeatherForecast_ReturnsFiveItems()
    {
        // Arrange
        using var client = _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });

        // Act
        var response = await client.GetAsync("/weatherforecast");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadFromJsonAsync<WeatherForecastDto[]>();
        Assert.NotNull(payload);
        Assert.Equal(5, payload!.Length);
        // basic shape assertions
        Assert.All(payload!, p => Assert.InRange(p.TemperatureC, -100, 100));
        Assert.All(payload!, p => Assert.NotEqual(default, p.Date));
    }

    private record WeatherForecastDto(DateOnly Date, int TemperatureC, string? Summary, int TemperatureF);
}
