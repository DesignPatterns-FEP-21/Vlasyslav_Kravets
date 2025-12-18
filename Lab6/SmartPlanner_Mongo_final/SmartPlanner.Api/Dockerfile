FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY SmartPlanner.Api/SmartPlanner.Api.csproj SmartPlanner.Api/
RUN dotnet restore SmartPlanner.Api/SmartPlanner.Api.csproj

COPY SmartPlanner.Api/ SmartPlanner.Api/
WORKDIR /src/SmartPlanner.Api

RUN dotnet publish -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENV ASPNETCORE_URLS=http://0.0.0.0:8080

ENTRYPOINT ["dotnet", "SmartPlanner.Api.dll"]
