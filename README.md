# System Monitor

Небольшая программа для Windows: температура процессора и видеокарты, загрузка памяти, частота, диск, батарея,
топ процессов. Тёмный интерфейс, значок в трее и мини-окно поверх всех окон. Работает без установки.

![Главное окно](docs/screenshots/main.png)

> На скриншотах подставлены примерные значения: так выглядит интерфейс.

## Возможности

- **Процессор:** температура, частота и мощность.
- **Память:** процент и объём (ГБ).
- **Видеокарта:** температура и загрузка (по умолчанию выключено).
- **Диск:** температура и занятое место.
- **Вентилятор** и **батарея** с состоянием зарядки (по умолчанию выключено).
- **Топ-5 процессов** по нагрузке на процессор или по памяти. Процессы с одинаковым именем складываются в одну строку.
- **Значок в трее** с температурой процессора, подробности во всплывающей подсказке.
- **Мини-окно:** маленькая плашка поверх окон с CPU, GPU и RAM. Перетаскивается, положение запоминается.
- Каждую карточку можно включить или выключить в настройках, настройки запоминаются.
- **Экономный режим:** в трее программа опрашивает только процессор и память и работает с пониженным приоритетом.

| Настройки | Мини-окно |
|---|---|
| ![Настройки](docs/screenshots/settings.png) | ![Мини-окно](docs/screenshots/mini-window.png) |

## Установка

1. Скачайте `SystemMonitor.zip` из раздела **Releases** и распакуйте в любую папку.
2. Один раз запустите `Установить_драйвер.bat`. Он ставит драйвер **PawnIO** (через winget), без него температура
   процессора AMD показывается как 0 °C. После установки лучше перезагрузить компьютер.
3. Запустите `SystemMonitor.exe` и подтвердите запрос прав администратора: без них датчики не читаются.

Требования: Windows 10 или 11 (нужен .NET Framework 4.7.2+, он входит в состав Windows).
Если SmartScreen показывает предупреждение, нажмите «Подробнее» и «Выполнить в любом случае»: у файла нет платной
цифровой подписи.

## Сборка из исходников

Нужен только Windows (компилятор `csc.exe` входит в .NET Framework) и доступ в интернет:

```bat
git clone https://github.com/BaZaWW/SYSTEM_monitor.git
cd SYSTEM_monitor
build.bat
```

Скрипт скачивает LibreHardwareMonitor v0.9.6, компилирует `src/App.cs` и собирает `dist\SystemMonitor.zip`.

### Автоматические релизы

В репозитории есть workflow GitHub Actions. Чтобы выпустить релиз, поставьте тег:

```bash
git tag v1.0.0
git push origin v1.0.0
```

Сборка запустится на GitHub, а `SystemMonitor.zip` появится в разделе Releases.

## Известные ограничения

- Набор датчиков зависит от железа. У встроенной графики температура часто недоступна, у ноутбуков вентилятор
  обычно не отдаётся: в таких карточках будет прочерк или «Нет данных».
- Температура процессора AMD требует драйвера PawnIO.
- Видеокарта опрашивается, только когда включена её карточка или мини-окно (чтобы не будить дискретную графику зря).

## Благодарности

Показания датчиков читает [LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor)
(MPL-2.0). Подробности в [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).

## Лицензия

[MIT](LICENSE)

---

## English (short)

**System Monitor** is a small Windows tray utility showing CPU/GPU temperature, RAM usage, CPU clock and power, disk,
battery and a top-5 process list, with a dark UI and an always-on-top mini window. Sensors are read through
LibreHardwareMonitor. Download `SystemMonitor.zip` from Releases, run `Установить_драйвер.bat` once (installs the
PawnIO driver, needed for AMD CPU temperature), then start `SystemMonitor.exe` as administrator.
Build from source with `build.bat` (Windows, .NET Framework C# compiler).
