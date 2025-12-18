#!/bin/bash
set -e
./create_and_build.sh
mkdir -p logs pids
dotnet run --project SmartDevice.Light > logs/light.log 2>&1 & echo $! > ./pids/light.pid
sleep 0.4
dotnet run --project SmartDevice.Speaker > logs/speaker.log 2>&1 & echo $! > ./pids/speaker.pid
sleep 0.4
dotnet run --project SmartDevice.Curtains > logs/curtains.log 2>&1 & echo $! > ./pids/curtains.pid
sleep 0.4
dotnet run --project SmartApp.Web > logs/web.log 2>&1 & echo $! > ./pids/web.pid
echo "Started services. Logs: logs/*.log. PIDs: pids/*.pid"
echo "To stop: kill $(cat ./pids/web.pid) $(cat ./pids/light.pid) $(cat ./pids/speaker.pid) $(cat ./pids/curtains.pid)"
