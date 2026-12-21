# Сторонние компоненты

## LibreHardwareMonitor (LibreHardwareMonitorLib)

- Проект: https://github.com/LibreHardwareMonitor/LibreHardwareMonitor
- Лицензия: Mozilla Public License 2.0 (MPL-2.0)
- Используемая версия: v0.9.6, без изменений. Библиотеки скачиваются из официального релиза при сборке
  (`scripts/fetch-libs.ps1`) и входят в готовый архив вместе со своими зависимостями (HidSharp, BlackSharp.Core,
  DiskInfoToolkit, RAMSPDToolkit и системные библиотеки .NET). Их лицензии указаны в репозитории LibreHardwareMonitor.
- Исходный код библиотеки доступен по ссылке выше (тег `v0.9.6`).

## PawnIO

Драйвер для доступа к датчикам процессора. В репозиторий и в архив **не входит**: пользователь устанавливает его
сам (`Установить_драйвер.bat` запускает установку через winget).

- https://github.com/namazso/PawnIO.Setup
