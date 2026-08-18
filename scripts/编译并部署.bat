@echo off
setlocal
cd /d "%~dp0.."
powershell -NoProfile -ExecutionPolicy Bypass -File ".\scripts\build-deploy.ps1"
if errorlevel 1 (
    echo.
    echo Build/deploy failed.
    pause
    exit /b 1
)
echo.
echo Done.
pause
