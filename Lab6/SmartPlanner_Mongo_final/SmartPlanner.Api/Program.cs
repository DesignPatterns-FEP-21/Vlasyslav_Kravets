using Serilog;
using SmartPlanner.Api.Data;
using SmartPlanner.Api.Services.Planner;
using SmartPlanner.Api.Services.Scheduling;
using SmartPlanner.Api.Services.Weather;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) =>
    lc.ReadFrom.Configuration(ctx.Configuration)
      .WriteTo.Console()
);

builder.Services.AddControllers();

builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));
var mongoSettings = builder.Configuration.GetSection("MongoDbSettings").Get<MongoDbSettings>() ?? new MongoDbSettings { ConnectionString = "mongodb://localhost:27017", DatabaseName = "smartplanner" };
builder.Services.AddSingleton(mongoSettings);
builder.Services.AddSingleton<MongoDbContext>();

builder.Services.AddScoped<IPlanRepository, PlanMongoRepository>();

builder.Services.AddHttpClient<IWeatherApiClient, OpenWeatherMapClient>();
builder.Services.AddSingleton<WeatherStation>();
builder.Services.AddScoped<IDayPlanner, DayPlanner>();
builder.Services.AddHostedService<WeatherPollingService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseSerilogRequestLogging();

// ===== STATIC FILES =====
app.UseDefaultFiles();
app.UseStaticFiles();

// важливо: API повинен знати, що "/" повертає index.html
app.MapFallbackToFile("index.html");

// ===== API =====
app.MapControllers();

app.Run();
