using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:5001");
builder.Services.AddControllers();
var app = builder.Build();
app.MapControllers();
app.Run();
