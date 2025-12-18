using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace SmartApp.Tests.Integration;

public class ApiIntegrationTests
{
    private readonly HttpClient _http = new HttpClient();

    [Fact]
    public async Task Speaker_Status_ReturnsJson()
    {
        var r = await _http.GetAsync("http://localhost:5002/status");
        Assert.True(r.IsSuccessStatusCode);
        var s = await r.Content.ReadAsStringAsync();
        Assert.Contains("Speaker", s);
    }

    [Fact]
    public async Task Light_Status_ReturnsJson()
    {
        var r = await _http.GetAsync("http://localhost:5001/status");
        Assert.True(r.IsSuccessStatusCode);
        var s = await r.Content.ReadAsStringAsync();
        Assert.Contains("Light", s);
    }

    [Fact]
    public async Task Curtains_Status_ReturnsJson()
    {
        var r = await _http.GetAsync("http://localhost:5003/status");
        Assert.True(r.IsSuccessStatusCode);
        var s = await r.Content.ReadAsStringAsync();
        Assert.Contains("Curtains", s);
    }
}
