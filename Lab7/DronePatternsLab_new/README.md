# DronePatternsLab (C#)

Converted implementation of the patterns lab (originally provided as a PDF) into C#.
This solution contains:
- DronePatternsLab.Core: class library implementing Template Method, Bridge, Strategy, Factory, Observer, Chain of Responsibility.
- DronePatternsLab.Api: Minimal ASP.NET Core Web API exposing endpoints:
  - POST /mission/run
  - GET /mission/status/{id}
  - GET /mission/result/{id}
- DronePatternsLab.Tests: xUnit tests (unit + simple integration).

Open the solution `DronePatternsLab.sln` in Visual Studio 2022/2023 and restore NuGet packages.

Notes:
- This is a focused, runnable skeleton implementing the required patterns and 5 missions.
- Missions run synchronously in the API for simplicity and deterministic behavior.
