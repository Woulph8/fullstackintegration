@echo off
echo Starting Full Stack Application...
echo.

echo Starting API Server...
start "API Server" cmd /k "cd /d Server && dotnet run"

echo Waiting 5 seconds for server to start...
timeout /t 5 /nobreak >nul

echo Starting Blazor Client...
start "Blazor Client" cmd /k "cd /d Client && dotnet run"

echo.
echo Both applications are starting...
echo API Server: http://localhost:5226
echo Blazor Client: https://localhost:7028 or http://localhost:5204
echo.
echo Press any key to exit this script (applications will continue running)
pause >nul