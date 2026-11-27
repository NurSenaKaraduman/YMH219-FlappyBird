@echo off
setlocal
cd /d "%~dp0"
dotnet build "src\FlappyBird\FlappyBird.csproj" --nologo -v quiet
if errorlevel 1 (
    pause
    exit /b 1
)
start "" "%~dp0src\FlappyBird\bin\Debug\net10.0-windows\FlappyBird.exe"
exit /b 0
