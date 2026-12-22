@echo off
chcp 65001 >nul
echo Installing the PawnIO driver (needed to read CPU temperature)...
echo Установка драйвера PawnIO (нужен для чтения температуры процессора)...
echo.
winget install --id namazso.PawnIO -e --accept-package-agreements --accept-source-agreements
if errorlevel 1 (
  echo.
  echo winget failed. Opening the download page, install the driver manually.
  echo Не удалось установить через winget. Сейчас откроется страница загрузки, установите драйвер вручную.
  start https://github.com/namazso/PawnIO.Setup/releases/latest
) else (
  echo.
  echo Done! Now start SystemMonitor.exe again.
  echo Готово! Теперь запустите SystemMonitor.exe заново.
)
echo.
pause
