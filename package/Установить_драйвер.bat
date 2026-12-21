@echo off
chcp 65001 >nul
echo Установка драйвера PawnIO (нужен для чтения температуры процессора)...
echo.
winget install --id namazso.PawnIO -e --accept-package-agreements --accept-source-agreements
if errorlevel 1 (
  echo.
  echo Не удалось установить через winget.
  echo Сейчас откроется страница, где можно скачать установщик вручную:
  start https://github.com/namazso/PawnIO.Setup/releases/latest
) else (
  echo.
  echo Готово! Теперь запустите SystemMonitor.exe заново.
)
echo.
pause
