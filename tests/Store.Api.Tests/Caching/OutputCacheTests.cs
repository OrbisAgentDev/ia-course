using Microsoft.AspNetCore.Mvc.Testing;

namespace Store.Api.Tests.Caching;

public class OutputCacheTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task WeatherForecast_ReturnsCachedResponseOnRepeatCalls()
    {
        var client = factory.CreateClient();
        var first = await client.GetStringAsync("/weatherforecast");
        var second = await client.GetStringAsync("/weatherforecast");
        Assert.Equal(first, second);
    }
}
