using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using DronePatternsLab.Core.Factory;
using DronePatternsLab.Core.Config;
using DronePatternsLab.Core.Utils;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.MapGet("/", () => "DronePatternsLab API is running");


app.MapPost("/mission/run", (MissionConfig cfg) =>
{
    var (mission, bus) = MissionFactory.CreateFromConfig(cfg);
    MissionRegistry.Register(mission);

    var result = mission.ExecuteMission();

    return Results.Ok(new
    {
        mission_id = mission.Config.MissionId,
        result
    });
});

app.MapGet("/mission/status/{id}", (string id) =>
{
    var m = MissionRegistry.Get(id);
    if (m is null) return Results.NotFound();

    return Results.Ok(new
    {
        mission_id = id,
        status = m.Status
    });
});

app.MapGet("/mission/result/{id}", (string id) =>
{
    var m = MissionRegistry.Get(id);
    if (m is null) return Results.NotFound();

    return Results.Ok(new
    {
        mission_id = id,
        status = m.Status,
        result = m.Result
    });
});

app.Run();
