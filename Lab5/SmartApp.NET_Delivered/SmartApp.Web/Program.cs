using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/{device}/status", async (string device, IHttpClientFactory http) => {
    var url = DeviceUrl(device, "/status");
    try {
        var client = http.CreateClient();
        var resp = await client.GetAsync(url);
        var s = await resp.Content.ReadAsStringAsync();
        return Results.Content(s, "application/json");
    } catch (System.Exception ex) {
        return Results.Problem(ex.Message);
    }
});

app.MapPost("/api/{device}/power/{state}", async (string device, string state, IHttpClientFactory http) => {
    var url = DeviceUrl(device, $"/power/{state}");
    try {
        var client = http.CreateClient();
        var resp = await client.PostAsync(url, null);
        var s = await resp.Content.ReadAsStringAsync();
        return Results.Content(s, "application/json");
    } catch (System.Exception ex) {
        return Results.Problem(ex.Message);
    }
});

app.MapPost("/api/speaker/volume/{value:int}", async (int value, IHttpClientFactory http) => {
    var url = DeviceUrl("speaker", $"/volume/{value}");
    try {
        var client = http.CreateClient();
        var resp = await client.PostAsync(url, null);
        var s = await resp.Content.ReadAsStringAsync();
        return Results.Content(s, "application/json");
    } catch (System.Exception ex) {
        return Results.Problem(ex.Message);
    }
});

app.MapPost("/api/light/brightness/{value:int}", async (int value, IHttpClientFactory http) => {
    var url = DeviceUrl("light", $"/brightness/{value}");
    try {
        var client = http.CreateClient();
        var resp = await client.PostAsync(url, null);
        var s = await resp.Content.ReadAsStringAsync();
        return Results.Content(s, "application/json");
    } catch (System.Exception ex) {
        return Results.Problem(ex.Message);
    }
});

app.MapPost("/api/curtains/position/{value:int}", async (int value, IHttpClientFactory http) => {
    var url = DeviceUrl("curtains", $"/position/{value}");
    try {
        var client = http.CreateClient();
        var resp = await client.PostAsync(url, null);
        var s = await resp.Content.ReadAsStringAsync();
        return Results.Content(s, "application/json");
    } catch (System.Exception ex) {
        return Results.Problem(ex.Message);
    }
});

string DeviceUrl(string device, string path) => device.ToLower() switch
{
    "speaker" => $"http://localhost:5002{path}",
    "light" => $"http://localhost:5001{path}",
    "curtains" => $"http://localhost:5003{path}",
    _ => throw new System.Exception("Unknown device")
};

app.Run("http://0.0.0.0:5000");
