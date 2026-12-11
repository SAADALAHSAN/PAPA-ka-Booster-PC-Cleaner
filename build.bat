@echo off
echo ========================================================
echo      PAPA ka Booster 3D Pro - Compilation Script
echo ========================================================
echo.

set CSC=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe
set WPFLIB=C:\Windows\Microsoft.NET\Framework64\v4.0.30319\WPF

if not exist "%CSC%" (
    echo [ERROR] C# compiler not found at %CSC%
    pause
    exit /b 1
)

echo Compiling PAPA ka Booster 3D Pro v3.0 (x64 DirectX Viewport3D + NT Kernel)...
"%CSC%" /target:winexe /platform:x64 /lib:"%WPFLIB%" /r:WindowsBase.dll /r:PresentationCore.dll /r:PresentationFramework.dll /r:System.Xaml.dll /r:System.ServiceProcess.dll /r:System.Windows.Forms.dll /r:System.Drawing.dll /win32manifest:app.manifest /win32icon:icon.ico /out:"PAPA ka Booster.exe" NativeEngines.cs Controls3D.cs MiniHudWindow.cs PapaKaBooster.cs

if %ERRORLEVEL% equ 0 (
    echo.
    echo [SUCCESS] "PAPA ka Booster.exe" 3D Pro successfully built!
    echo Location: %~dp0PAPA ka Booster.exe
) else (
    echo.
    echo [ERROR] Compilation failed with error code %ERRORLEVEL%
)

echo.
pause
