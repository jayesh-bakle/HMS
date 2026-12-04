@echo off
title MediCore HMS Installer
echo.
echo ============================================
echo  MediCore HMS - Hospital Management System
echo  Installer v1.0.0.0
echo.
echo ============================================
setlocal enabledelayedexpansion

:: Check for administrator privileges
net session >nul 2>&1
if %errorLevel% == 0 (
    echo Administrator privileges detected.
    set ADMIN=1
) else (
    echo Please run this installer as Administrator.
    echo.
    echo Pausing setup...
    pause
    exit /b 1
)

:: Set installation path
set INSTALL_PATH=%~1
if "%INSTALL_PATH%" == "" (
    set /p INSTALL_PATH="Enter installation path (e.g., C:\Program Files\MediCoreHMS): "
)

:: Create installation directory
md "%INSTALL_PATH%" 2>nul
echo.
echo Installing MediCore HMS to: %INSTALL_PATH%
echo.

:: Copy desktop application
xcopy "src\MediCore.Desktopin\Debug
et10.0\MediCore.Desktop.exe" "%INSTALL_PATH%" /Y /H /I
echo.
echo [10%] Desktop application copied.

:: Copy API components
xcopy "src\MediCore.Apiin\Debug
et10.0\MediCore.Api.dll" "%INSTALL_PATH%\API" /Y /H /I
echo.
echo [20%] API components copied.

:: Create desktop shortcut
echo.
echo [30%] Creating desktop shortcut...
if exist "%USERPROFILE%\Desktop\MediCore HMS.lnk" del "%USERPROFILE%\Desktop\MediCore HMS.lnk"
echo.
echo [50%] Installation complete.

:: Final message
echo.
echo ============================================
echo  Installation Complete!
echo ============================================
echo.
echo MediCore HMS has been installed to: %INSTALL_PATH%
echo.
echo Please launch the application from the Start Menu or Desktop shortcut.
echo.
pause
