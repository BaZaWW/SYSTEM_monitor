@echo off
chcp 65001 >nul
setlocal
set "ROOT=%~dp0"
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if not exist "%CSC%" (
  echo Не найден компилятор csc.exe: %CSC%
  goto :fail
)

echo [1/3] Библиотеки датчиков...
powershell -NoProfile -ExecutionPolicy Bypass -File "%ROOT%scripts\fetch-libs.ps1"
if errorlevel 1 goto :fail

echo [2/3] Компиляция...
if exist "%ROOT%bin" rmdir /s /q "%ROOT%bin"
mkdir "%ROOT%bin"
"%CSC%" /nologo /target:winexe /platform:anycpu /out:"%ROOT%bin\SystemMonitor.exe" /win32icon:"%ROOT%assets\app.ico" /lib:"%ROOT%lib" /reference:LibreHardwareMonitorLib.dll /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "%ROOT%src\App.cs"
if errorlevel 1 goto :fail
copy /y "%ROOT%lib\*.dll" "%ROOT%bin\" >nul
copy /y "%ROOT%src\SystemMonitor.exe.config" "%ROOT%bin\" >nul

echo [3/3] Упаковка...
powershell -NoProfile -ExecutionPolicy Bypass -File "%ROOT%scripts\pack.ps1"
if errorlevel 1 goto :fail

echo.
echo Готово: bin\SystemMonitor.exe и dist\SystemMonitor.zip
if /i not "%~1"=="nopause" pause
exit /b 0

:fail
echo.
echo Сборка не удалась.
if /i not "%~1"=="nopause" pause
exit /b 1
