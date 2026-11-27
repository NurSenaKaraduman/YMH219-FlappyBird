@echo off
cd /d "%~dp0"
dotnet run --project "src\FlappyBird\FlappyBird.csproj"
if errorlevel 1 pause
