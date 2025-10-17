@echo off
REM Smart Browser AI - Build Script (CMD wrapper)
REM This script calls the PowerShell build script

echo ==========================================
echo   Smart Browser AI - Build Script
echo ==========================================
echo.

REM Check if PowerShell is available
where powershell >nul 2>nul
if %ERRORLEVEL% NEQ 0 (
    echo Error: PowerShell is not available!
    echo Please install PowerShell or use Visual Studio to build.
    pause
    exit /b 1
)

REM Run PowerShell build script
powershell -ExecutionPolicy Bypass -File "%~dp0build.ps1" %*

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo Build failed!
    pause
    exit /b 1
)

echo.
echo Build completed successfully!
pause
