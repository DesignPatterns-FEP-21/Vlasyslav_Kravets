#!/bin/bash
set -e
dotnet new sln -n SmartApp || true
dotnet sln SmartApp.sln add SmartDevice.Base/SmartDevice.Base.csproj SmartDevice.Light/SmartDevice.Light.csproj SmartDevice.Speaker/SmartDevice.Speaker.csproj SmartDevice.Curtains/SmartDevice.Curtains.csproj SmartApp.Web/SmartApp.Web.csproj SmartApp.Tests/SmartApp.Tests.csproj || true
dotnet restore
dotnet build
echo "Solution created and built. Use run_all.sh to start services or run each project separately."
