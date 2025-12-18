# SmartPlanner.Api

This is a minimal ASP.NET Core Web API implementing the Smart Day Planner from your assignment.
It uses MySQL (Pomelo) via EF Core. Configure OpenWeather API key in appsettings.json or environment variables.

## Run in Visual Studio
- Open the folder `SmartPlanner.Api` in Visual Studio or open the .csproj.
- Restore NuGet packages.
- Update appsettings.json -> OpenWeather:ApiKey or set environment variable.
- Run the project. (If MySQL not available locally, use Docker compose provided in root.)

## Docker
Run `docker-compose up --build` from the root folder.
