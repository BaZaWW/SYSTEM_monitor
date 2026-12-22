using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("System Monitor")]
[assembly: AssemblyProduct("System Monitor")]
[assembly: AssemblyVersion("2.0.0.0")]

namespace SystemMonitor
{
    // ───────────────────────── язык ─────────────────────────
    static class L
    {
        public static string Lang = "en";

        static readonly Dictionary<string, string[]> D = new Dictionary<string, string[]>
        {
            { "nodata", new[] { "No data", "Нет данных" } },
            { "sensors.fail", new[] { "Could not start sensors: {0}", "Не удалось запустить датчики: {0}" } },
            { "status.ok", new[] { "Sensors are working", "Датчики работают" } },
            { "status.nocpu", new[] { "No CPU temperature: install the PawnIO driver (Install_driver.bat)", "Нет температуры CPU: установите драйвер PawnIO (Install_driver.bat)" } },
            { "hint.none", new[] { "No cards enabled.\nOpen settings in the top-right corner.", "Нет включённых карточек.\nОткройте настройки в правом верхнем углу." } },

            { "title.cpu", new[] { "CPU", "ПРОЦЕССОР" } },
            { "title.ram", new[] { "MEMORY", "ПАМЯТЬ" } },
            { "title.freq", new[] { "CPU CLOCK", "ЧАСТОТА CPU" } },
            { "title.gpu", new[] { "GPU", "ВИДЕОКАРТА" } },
            { "title.disk", new[] { "DISK", "ДИСК" } },
            { "title.fan", new[] { "FAN", "ВЕНТИЛЯТОР" } },
            { "title.batt", new[] { "BATTERY", "БАТАРЕЯ" } },
            { "unit.ram", new[] { "% USED", "% ЗАНЯТО" } },
            { "unit.freq", new[] { "GHz", "ГГц" } },
            { "unit.fan", new[] { "RPM", "об/мин" } },
            { "unit.batt", new[] { "% CHARGE", "% ЗАРЯДА" } },
            { "gb", new[] { "GB", "ГБ" } },
            { "mb", new[] { "MB", "МБ" } },
            { "ghz", new[] { "GHz", "ГГц" } },

            { "sub.power", new[] { "CPU power: {0:0.0} W", "Мощность процессора: {0:0.0} Вт" } },
            { "sub.power.none", new[] { "CPU power: no data", "Мощность процессора: нет данных" } },
            { "sub.load", new[] { "Load: {0} %", "Загрузка: {0} %" } },
            { "sub.used", new[] { "Used: {0} %", "Занято: {0} %" } },
            { "sub.fan.none", new[] { "Fan sensor not found", "Датчик вентилятора не найден" } },

            { "batt.none", new[] { "No battery detected", "Батарея не обнаружена" } },
            { "batt.nodata", new[] { "No charge data", "Нет данных о заряде" } },
            { "batt.charging", new[] { "Charging", "Заряжается" } },
            { "batt.full", new[] { "Fully charged", "Полностью заряжена" } },
            { "batt.plugged", new[] { "Plugged in", "Подключено к сети" } },
            { "batt.onbatt", new[] { "On battery", "Работает от батареи" } },
            { "batt.left", new[] { " · {0} h {1:00} min left", " · осталось {0} ч {1:00} мин" } },
            { "batt.err", new[] { "No battery data", "Нет данных о батарее" } },

            { "proc.title", new[] { "TOP PROCESSES", "ТОП ПРОЦЕССОВ" } },
            { "proc.tab.mem", new[] { "MEMORY", "ПАМЯТЬ" } },
            { "proc.wait", new[] { "Collecting data…", "Собираю данные…" } },

            { "tray.open", new[] { "Open", "Открыть" } },
            { "tray.mini", new[] { "Mini window", "Мини-окно" } },
            { "tray.exit", new[] { "Exit", "Выход" } },
            { "mini.open", new[] { "Open main window", "Открыть главное окно" } },
            { "mini.close", new[] { "Close mini window", "Закрыть мини-окно" } },

            { "set.title", new[] { "SETTINGS", "НАСТРОЙКИ" } },
            { "set.head1", new[] { "SHOW CARDS", "ПОКАЗЫВАТЬ КАРТОЧКИ" } },
            { "set.head2", new[] { "OTHER", "ПРОЧЕЕ" } },
            { "set.lang", new[] { "Language", "Язык" } },
            { "lang.auto", new[] { "Auto", "Авто" } },
            { "set.Cpu", new[] { "CPU: temperature", "Процессор: температура" } },
            { "set.Ram", new[] { "Memory", "Память" } },
            { "set.Freq", new[] { "CPU clock and power", "Частота и мощность CPU" } },
            { "set.Gpu", new[] { "GPU: temperature and load", "Видеокарта: температура и нагрузка" } },
            { "set.Disk", new[] { "Disk: temperature", "Диск: температура" } },
            { "set.Fan", new[] { "Fan", "Вентилятор" } },
            { "set.Battery", new[] { "Battery and charging", "Батарея и зарядка" } },
            { "set.Procs", new[] { "Top 5 processes", "Топ-5 процессов" } },
            { "set.Tray", new[] { "Tray icon", "Значок в трее" } },
            { "set.TopMost", new[] { "Always on top", "Поверх всех окон" } },
            { "set.Mini", new[] { "Mini window: CPU, GPU, RAM", "Мини-окно: CPU, GPU, RAM" } },
        };

        public static string T(string key)
        {
            string[] v;
            if (!D.TryGetValue(key, out v)) return key;
            return v[Lang == "ru" ? 1 : 0];
        }

        // setting: "auto" (по языку Windows), "en" или "ru"
        public static void Set(string setting)
        {
            string lang = setting;
            if (lang != "en" && lang != "ru")
                lang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru" ? "ru" : "en";
            Lang = lang;
            var ci = new CultureInfo(lang == "ru" ? "ru-RU" : "en-US");
            CultureInfo.DefaultThreadCurrentCulture = ci;
            Thread.CurrentThread.CurrentCulture = ci;
        }
    }

    // ───────────────────────── палитра ─────────────────────────
    static class Theme
    {
        public static readonly Color Bg = ColorTranslator.FromHtml("#0b0d13");
        public static readonly Color Card = ColorTranslator.FromHtml("#151823");
        public static readonly Color Border = ColorTranslator.FromHtml("#1f2434");
        public static readonly Color CardHover = ColorTranslator.FromHtml("#1d2130");
        public static readonly Color Track = ColorTranslator.FromHtml("#222736");
        public static readonly Color Text = ColorTranslator.FromHtml("#f2f4fa");
        public static readonly Color Soft = ColorTranslator.FromHtml("#c9cee0");
        public static readonly Color Muted = ColorTranslator.FromHtml("#7b83a0");
        public static readonly Color Green = ColorTranslator.FromHtml("#3ddc97");
        public static readonly Color Orange = ColorTranslator.FromHtml("#ff9f43");
        public static readonly Color Blue = ColorTranslator.FromHtml("#4dabf7");

        static KeyValuePair<float, Color>[] S(params object[] a)
        {
            var r = new KeyValuePair<float, Color>[a.Length / 2];
            for (int i = 0; i < r.Length; i++)
                r[i] = new KeyValuePair<float, Color>(Convert.ToSingle(a[i * 2]), ColorTranslator.FromHtml((string)a[i * 2 + 1]));
            return r;
        }

        public static readonly KeyValuePair<float, Color>[] TempStops =
            S(0, "#3ddc97", 50, "#3ddc97", 65, "#f5d547", 78, "#ff9f43", 90, "#ff4d5e", 110, "#ff4d5e");
        public static readonly KeyValuePair<float, Color>[] RamStops =
            S(0, "#4dabf7", 60, "#4dabf7", 80, "#b197fc", 92, "#ff4d5e", 100, "#ff4d5e");
        public static readonly KeyValuePair<float, Color>[] DiskStops =
            S(0, "#3ddc97", 40, "#3ddc97", 50, "#f5d547", 60, "#ff9f43", 70, "#ff4d5e", 90, "#ff4d5e");
        public static readonly KeyValuePair<float, Color>[] BattStops =
            S(0, "#ff4d5e", 15, "#ff4d5e", 30, "#ff9f43", 50, "#f5d547", 70, "#3ddc97", 100, "#3ddc97");
        // для карточек, где максимум плавающий: ключ = доля шкалы в процентах
        public static readonly KeyValuePair<float, Color>[] FreqStops =
            S(0, "#22d3ee", 55, "#22d3ee", 80, "#a78bfa", 100, "#f472b6");
        public static readonly KeyValuePair<float, Color>[] FanStops =
            S(0, "#2dd4bf", 60, "#2dd4bf", 85, "#f5d547", 100, "#ff9f43");

        public static Color Lerp(KeyValuePair<float, Color>[] stops, float v)
        {
            if (v <= stops[0].Key) return stops[0].Value;
            for (int i = 0; i < stops.Length - 1; i++)
            {
                float a = stops[i].Key, b = stops[i + 1].Key;
                if (v <= b)
                {
                    float t = (v - a) / (b - a);
                    Color ca = stops[i].Value, cb = stops[i + 1].Value;
                    return Color.FromArgb(
                        (int)Math.Round(ca.R + (cb.R - ca.R) * t),
                        (int)Math.Round(ca.G + (cb.G - ca.G) * t),
                        (int)Math.Round(ca.B + (cb.B - ca.B) * t));
                }
            }
            return stops[stops.Length - 1].Value;
        }
    }

    // ───────────────────────── настройки ─────────────────────────
    class Settings
    {
        public bool Cpu = true, Ram = true, Freq = true, Gpu = false, Disk = true, Fan = false,
                    Battery = false, Procs = true, Tray = true, TopMost = false, Mini = false;
        public int MiniX = -1, MiniY = -1;
        public string Lang = "auto";

        static string FilePath()
        {
            return Path.Combine(Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SystemMonitor"), "settings.ini");
        }

        public bool Get(string k)
        {
            switch (k)
            {
                case "Cpu": return Cpu;
                case "Ram": return Ram;
                case "Freq": return Freq;
                case "Gpu": return Gpu;
                case "Disk": return Disk;
                case "Fan": return Fan;
                case "Battery": return Battery;
                case "Procs": return Procs;
                case "Mini": return Mini;
                case "Tray": return Tray;
                case "TopMost": return TopMost;
            }
            return false;
        }

        public void Set(string k, bool v)
        {
            switch (k)
            {
                case "Cpu": Cpu = v; break;
                case "Ram": Ram = v; break;
                case "Freq": Freq = v; break;
                case "Gpu": Gpu = v; break;
                case "Disk": Disk = v; break;
                case "Fan": Fan = v; break;
                case "Battery": Battery = v; break;
                case "Procs": Procs = v; break;
                case "Mini": Mini = v; break;
                case "Tray": Tray = v; break;
                case "TopMost": TopMost = v; break;
            }
        }

        public static readonly string[] Keys =
            { "Cpu", "Ram", "Freq", "Gpu", "Disk", "Fan", "Battery", "Procs", "Tray", "TopMost", "Mini" };

        public static Settings Load()
        {
            var s = new Settings();
            try
            {
                if (File.Exists(FilePath()))
                    foreach (var line in File.ReadAllLines(FilePath()))
                    {
                        int i = line.IndexOf('=');
                        if (i <= 0) continue;
                        string k = line.Substring(0, i).Trim(), v = line.Substring(i + 1).Trim();
                        if (k == "MiniX") int.TryParse(v, out s.MiniX);
                        else if (k == "MiniY") int.TryParse(v, out s.MiniY);
                        else if (k == "Lang") s.Lang = v;
                        else s.Set(k, v == "1");
                    }
            }
            catch (Exception) { }
            return s;
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath()));
                var lines = new List<string>();
                foreach (var k in Keys) lines.Add(k + "=" + (Get(k) ? "1" : "0"));
                lines.Add("MiniX=" + MiniX);
                lines.Add("MiniY=" + MiniY);
                lines.Add("Lang=" + Lang);
                File.WriteAllLines(FilePath(), lines.ToArray());
            }
            catch (Exception) { }
        }
    }

    // ───────────────────────── данные ─────────────────────────
    class Snapshot
    {
        public float? CpuTemp, CpuClockMhz, CpuPower;
        public float? GpuTemp, GpuLoad;
        public float? DiskTemp, DiskUsed;
        public float? FanRpm;
        public float? BattPercent;
        public string CpuName = "", GpuName = "", DiskName = "", FanName = "";
        public int BattKind, BattRemainSec;
        public float RamPercent, RamUsedGb, RamTotalGb;
    }

    struct Sens
    {
        public string Type, Name;
        public float Value;
    }

    // ───────────────────────── чтение датчиков ─────────────────────────
    class SensorReader
    {
        public bool Ok;
        public string Error = "";
        object computer;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        class MEMORYSTATUSEX
        {
            public uint dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            public uint dwMemoryLoad;
            public ulong ullTotalPhys, ullAvailPhys, ullTotalPageFile, ullAvailPageFile,
                         ullTotalVirtual, ullAvailVirtual, ullAvailExtendedVirtual;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        public SensorReader()
        {
            try { Open(); Ok = true; }
            catch (Exception e) { Error = e.GetType().Name; }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        void Open()
        {
            var pc = new LibreHardwareMonitor.Hardware.Computer();
            pc.IsCpuEnabled = true;
            pc.Open();
            computer = pc;
        }

        // включаем нужное железо только когда оно действительно нужно
        public void Apply(bool gpu, bool storage, bool board)
        {
            if (!Ok) return;
            try { ApplyHw(gpu, storage, board); } catch (Exception) { }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        void ApplyHw(bool gpu, bool storage, bool board)
        {
            var pc = (LibreHardwareMonitor.Hardware.Computer)computer;
            if (pc.IsGpuEnabled != gpu) pc.IsGpuEnabled = gpu;
            if (pc.IsStorageEnabled != storage) pc.IsStorageEnabled = storage;
            if (pc.IsMotherboardEnabled != board) pc.IsMotherboardEnabled = board;
        }

        static readonly string[] CpuPreferred =
            { "CPU Package", "Core (Tctl/Tdie)", "Core (Tdie)", "Tctl/Tdie", "CPU Total", "Core Max" };

        static float? Pick(List<Sens> l, string type, float min, float max, params string[] preferred)
        {
            foreach (var n in preferred)
                foreach (var x in l)
                    if (x.Type == type && x.Name == n && x.Value > min && x.Value < max) return x.Value;
            float? best = null;
            foreach (var x in l)
                if (x.Type == type && x.Value > min && x.Value < max && (best == null || x.Value > best))
                    best = x.Value;
            return best;
        }

        static float? PickLoad(List<Sens> l, string name)
        {
            foreach (var x in l)
                if (x.Type == "Load" && x.Name == name) return x.Value;
            return null;
        }

        static float? CpuClock(List<Sens> l)
        {
            foreach (var x in l)
                if (x.Type == "Clock" && x.Name == "Cores (Average)" && x.Value > 0) return x.Value;
            float sum = 0; int n = 0;
            foreach (var x in l)
                if (x.Type == "Clock" && x.Name.StartsWith("Core #") && x.Value > 0) { sum += x.Value; n++; }
            return n > 0 ? (float?)(sum / n) : null;
        }

        static float? CpuPowerW(List<Sens> l)
        {
            foreach (var x in l)
                if (x.Type == "Power" && x.Name.IndexOf("Package", StringComparison.OrdinalIgnoreCase) >= 0 && x.Value > 0)
                    return x.Value;
            return null;
        }

        int cycle;
        bool diskCached, boardSeen;
        float? cDiskTemp, cDiskUsed, boardFan;
        string cDiskName = "", boardFanName = "";

        // full = false: окно скрыто, читаем только процессор и память (для значка в трее)
        public Snapshot Read(bool full, bool wantGpu)
        {
            var s = new Snapshot();
            if (Ok)
            {
                try { ReadHardware(s, full, wantGpu); }
                catch (Exception) { }
            }
            cycle++;
            var m = new MEMORYSTATUSEX();
            if (GlobalMemoryStatusEx(m))
            {
                s.RamPercent = m.dwMemoryLoad;
                s.RamTotalGb = m.ullTotalPhys / 1073741824f;
                s.RamUsedGb = (m.ullTotalPhys - m.ullAvailPhys) / 1073741824f;
            }
            if (full) ReadBattery(s);
            return s;
        }

        static void ReadBattery(Snapshot s)
        {
            try
            {
                var ps = SystemInformation.PowerStatus;
                var cs = ps.BatteryChargeStatus;
                if ((cs & BatteryChargeStatus.NoSystemBattery) != 0 || cs == BatteryChargeStatus.Unknown) { s.BattKind = 1; return; }
                float p = ps.BatteryLifePercent;
                if (p > 1f) { s.BattKind = 2; return; }
                s.BattPercent = p * 100f;
                bool charging = (cs & BatteryChargeStatus.Charging) != 0;
                bool plugged = ps.PowerLineStatus == PowerLineStatus.Online;
                if (charging) s.BattKind = 3;
                else if (plugged) s.BattKind = s.BattPercent >= 99f ? 4 : 5;
                else { s.BattKind = 6; s.BattRemainSec = ps.BatteryLifeRemaining; }
            }
            catch (Exception) { s.BattKind = 7; }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        void ReadHardware(Snapshot s, bool full, bool wantGpu)
        {
            var pc = (LibreHardwareMonitor.Hardware.Computer)computer;
            bool haveDiscreteGpu = false, haveDisk = false, haveCpu = false, storageRead = false;
            float? gpuFan = null; string gpuFanName = "";

            foreach (var hw in pc.Hardware)
            {
                string kind = hw.HardwareType.ToString();
                if (kind != "Cpu" && !full && !(wantGpu && kind.StartsWith("Gpu"))) continue;                              // окно скрыто
                if (kind == "Storage" && diskCached && cycle % 10 != 0) continue;  // диск: раз в 10 сек
                if (kind == "Motherboard" && boardSeen && cycle % 3 != 0) continue; // плата: раз в 3 сек

                hw.Update();
                var list = new List<Sens>();
                Collect(hw, list);
                foreach (var sub in hw.SubHardware) { sub.Update(); Collect(sub, list); }

                if (kind == "Cpu" && !haveCpu)
                {
                    haveCpu = true;
                    s.CpuTemp = Pick(list, "Temperature", 0.5f, 150f, CpuPreferred);
                    s.CpuClockMhz = CpuClock(list);
                    s.CpuPower = CpuPowerW(list);
                    s.CpuName = hw.Name;
                }
                else if (kind.StartsWith("Gpu"))
                {
                    bool discrete = kind != "GpuIntel";
                    if (s.GpuName == "" || (discrete && !haveDiscreteGpu))
                    {
                        s.GpuTemp = Pick(list, "Temperature", 0.5f, 150f, "GPU Core");
                        s.GpuLoad = PickLoad(list, "GPU Core");
                        s.GpuName = hw.Name;
                        haveDiscreteGpu = discrete;
                    }
                    foreach (var x in list)
                        if (x.Type == "Fan" && x.Value > 0 && (gpuFan == null || x.Value > gpuFan))
                        { gpuFan = x.Value; gpuFanName = x.Name; }
                }
                else if (kind == "Storage")
                {
                    storageRead = true;
                    if (!haveDisk)
                    {
                        float? t = Pick(list, "Temperature", 0.5f, 150f, "Temperature", "Composite Temperature");
                        if (t != null || s.DiskName == "")
                        {
                            s.DiskTemp = t;
                            s.DiskUsed = PickLoad(list, "Used Space");
                            s.DiskName = hw.Name;
                            if (t != null) haveDisk = true;
                        }
                    }
                }
                else if (kind == "Motherboard")
                {
                    boardSeen = true;
                    boardFan = null; boardFanName = "";
                    foreach (var x in list)
                        if (x.Type == "Fan" && x.Value > 0 && (boardFan == null || x.Value > boardFan))
                        { boardFan = x.Value; boardFanName = x.Name; }
                }
            }

            if (storageRead) { diskCached = true; cDiskTemp = s.DiskTemp; cDiskUsed = s.DiskUsed; cDiskName = s.DiskName; }
            else if (diskCached) { s.DiskTemp = cDiskTemp; s.DiskUsed = cDiskUsed; s.DiskName = cDiskName; }

            float? best = boardFan; string bestName = boardFanName;
            if (gpuFan.HasValue && (best == null || gpuFan > best)) { best = gpuFan; bestName = gpuFanName; }
            s.FanRpm = best;
            s.FanName = bestName;
        }

        static void Collect(LibreHardwareMonitor.Hardware.IHardware hw, List<Sens> list)
        {
            foreach (var sensor in hw.Sensors)
            {
                if (!sensor.Value.HasValue) continue;
                list.Add(new Sens
                {
                    Type = sensor.SensorType.ToString(),
                    Name = sensor.Name,
                    Value = sensor.Value.Value
                });
            }
        }

        public void Close()
        {
            if (!Ok) return;
            try { CloseHardware(); } catch (Exception) { }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        void CloseHardware() { ((LibreHardwareMonitor.Hardware.Computer)computer).Close(); }
    }

    // ───────────────────────── карточка с круговым индикатором ─────────────────────────
    class GaugeCard : Control
    {
        public string Title = "", Unit = "", Subtitle = "", Line2 = "";
        public float Max = 100;
        public KeyValuePair<float, Color>[] Stops;
        public bool StopsAreFraction;
        public Func<float, string> Format = delegate (float v) { return ((int)Math.Round(v)).ToString(); };
        float? target;
        float shown;
        bool dirty = true;
        Font fTitle, fValue, fUnit, fSub;

        public GaugeCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg;
        }

        public void SetData(float? value, string subtitle, string line2 = "")
        {
            target = value;
            if (subtitle != Subtitle || line2 != Line2) { Subtitle = subtitle; Line2 = line2; dirty = true; }
        }

        // возвращает true, пока индикатор ещё движется
        public bool Tick()
        {
            float goal = target.HasValue ? Math.Min(target.Value, Max) : 0f;
            float d = goal - shown;
            bool moving = Math.Abs(d) >= 0.01f * Max / 100f;
            if (moving) { shown += d * 0.12f; dirty = true; }
            else if (shown != goal) { shown = goal; dirty = true; }
            if (dirty) { dirty = false; Invalidate(); }
            return moving;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            float u = Math.Max(0.3f, Height / 96f);
            if (fTitle != null) { fTitle.Dispose(); fValue.Dispose(); fUnit.Dispose(); fSub.Dispose(); }
            fTitle = new Font("Segoe UI", 11.5f * u, FontStyle.Bold, GraphicsUnit.Pixel);
            fValue = new Font("Segoe UI", 34f * u, FontStyle.Bold, GraphicsUnit.Pixel);
            fUnit = new Font("Segoe UI", 14f * u, FontStyle.Regular, GraphicsUnit.Pixel);
            fSub = new Font("Segoe UI", 11.5f * u, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        public static GraphicsPath RoundRect(RectangleF r, float rad)
        {
            var p = new GraphicsPath();
            float d = rad * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (fTitle == null) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Bg);
            float u = Height / 96f;
            float pad = 18 * u;

            using (var path = RoundRect(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 16 * u))
            {
                using (var br = new SolidBrush(Theme.Card)) g.FillPath(br, path);
                using (var pn = new Pen(Theme.Border, 1f)) g.DrawPath(pn, path);
            }

            bool has = target.HasValue;
            float frac = Math.Max(0f, Math.Min(1f, shown / Max));
            Color col = has ? Theme.Lerp(Stops, StopsAreFraction ? frac * 100f : shown) : Theme.Muted;

            using (var near = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Near, FormatFlags = StringFormatFlags.NoWrap })
            using (var far = new StringFormat
            {
                Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Near,
                Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap
            })
            {
                // заголовок слева, устройство справа
                float titleW = g.MeasureString(Title, fTitle).Width;
                using (var br = new SolidBrush(Theme.Soft))
                    g.DrawString(Title, fTitle, br, pad, 13 * u, near);
                string sub = string.IsNullOrEmpty(Subtitle) ? L.T("nodata") : Subtitle;
                float sx = pad + titleW + 14 * u;
                using (var br = new SolidBrush(Theme.Muted))
                    g.DrawString(sub, fSub, br, new RectangleF(sx, 13.5f * u, Width - pad - sx, 18 * u), far);

                // крупное значение + единицы
                string vs = has ? Format(shown) : "—";
                var tight = StringFormat.GenericTypographic;
                SizeF sz = g.MeasureString(vs, fValue, PointF.Empty, tight);
                float vy = 28 * u;
                using (var br = new SolidBrush(col))
                    g.DrawString(vs, fValue, br, pad, vy, tight);
                using (var br = new SolidBrush(Theme.Muted))
                    g.DrawString(Unit, fUnit, br, pad + sz.Width + 6 * u, vy + sz.Height - fUnit.GetHeight(g) - 6 * u, tight);

                if (!string.IsNullOrEmpty(Line2))
                    using (var br = new SolidBrush(Theme.Soft))
                        g.DrawString(Line2, fSub, br,
                            new RectangleF(Width * 0.55f, vy + sz.Height - fSub.GetHeight(g) - 8 * u, Width * 0.45f - pad, 20 * u), far);
            }

            // полоска прогресса
            float bh = 7 * u, by = Height - 19 * u, bw = Width - 2 * pad;
            using (var tp = RoundRect(new RectangleF(pad, by, bw, bh), bh / 2))
            using (var br = new SolidBrush(Theme.Track))
                g.FillPath(br, tp);
            if (has && frac > 0.004f)
            {
                float fw = Math.Max(bh, bw * frac);
                using (var fp = RoundRect(new RectangleF(pad, by, fw, bh), bh / 2))
                using (var lg = new LinearGradientBrush(new RectangleF(pad - 1, by, fw + 2, bh),
                           Color.FromArgb(140, col), col, LinearGradientMode.Horizontal))
                    g.FillPath(lg, fp);
            }
        }
    }

    // ───────────────────────── переключатель ─────────────────────────
    class ToggleSwitch : Control
    {
        public bool Checked;
        public string Label = "";
        public event EventHandler CheckedChanged;
        float knob;
        System.Windows.Forms.Timer anim = new System.Windows.Forms.Timer { Interval = 15 };

        public ToggleSwitch()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Theme.Bg;
            Cursor = Cursors.Hand;
            anim.Tick += delegate
            {
                float goal = Checked ? 1f : 0f;
                knob += (goal - knob) * 0.3f;
                if (Math.Abs(goal - knob) < 0.01f) { knob = goal; anim.Stop(); }
                Invalidate();
            };
        }

        public void SetChecked(bool v)
        {
            Checked = v;
            knob = v ? 1f : 0f;
            Invalidate();
        }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            Checked = !Checked;
            anim.Start();
            if (CheckedChanged != null) CheckedChanged(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Bg);
            float h = Height, w = h * 1.8f;
            var rect = new RectangleF(Width - w - 1, 0, w - 1, h - 1);
            Color on = Theme.Blue, off = Theme.Track;
            Color c = Color.FromArgb(
                (int)(off.R + (on.R - off.R) * knob),
                (int)(off.G + (on.G - off.G) * knob),
                (int)(off.B + (on.B - off.B) * knob));
            using (var path = new GraphicsPath())
            {
                path.AddArc(rect.X, rect.Y, h - 1, h - 1, 90, 180);
                path.AddArc(rect.Right - (h - 1), rect.Y, h - 1, h - 1, 270, 180);
                path.CloseFigure();
                using (var br = new SolidBrush(c)) g.FillPath(br, path);
            }
            float d = h - 7;
            float x = rect.X + 3.5f + (rect.Width - d - 7) * knob;
            using (var br = new SolidBrush(Color.White)) g.FillEllipse(br, x, 3.5f, d, d);

            using (var f = new Font("Segoe UI", h * 0.54f, FontStyle.Regular, GraphicsUnit.Pixel))
            using (var br = new SolidBrush(Theme.Soft))
            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter,
                FormatFlags = StringFormatFlags.NoWrap
            })
                g.DrawString(Label, f, br, new RectangleF(0, 0, Width - w - 10, h), sf);
        }
    }

    // ───────────────────────── выбор из нескольких вариантов ─────────────────────────
    class SegmentedControl : Control
    {
        public string[] Items = new string[0];
        public int Index;
        public event EventHandler IndexChanged;

        public SegmentedControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Theme.Bg;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            int n = Items.Length;
            if (n == 0) return;
            int i = Math.Max(0, Math.Min(n - 1, (int)(e.X / (Width / (float)n))));
            if (i == Index) return;
            Index = i;
            Invalidate();
            if (IndexChanged != null) IndexChanged(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Bg);
            int n = Items.Length;
            if (n == 0) return;
            float h = Height - 1, w = Width - 1, seg = w / n;
            using (var path = GaugeCard.RoundRect(new RectangleF(0, 0, w, h), h / 2))
            using (var br = new SolidBrush(Theme.Track))
                g.FillPath(br, path);
            using (var path = GaugeCard.RoundRect(new RectangleF(seg * Index + 2, 2, seg - 4, h - 4), (h - 4) / 2))
            using (var br = new SolidBrush(Theme.Blue))
                g.FillPath(br, path);
            using (var f = new Font("Segoe UI", h * 0.46f, FontStyle.Bold, GraphicsUnit.Pixel))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
                for (int i = 0; i < n; i++)
                    using (var br = new SolidBrush(i == Index ? Theme.Bg : Theme.Soft))
                        g.DrawString(Items[i], f, br, new RectangleF(seg * i, 0, seg, h), sf);
        }
    }

    // ───────────────────────── кнопка настроек ─────────────────────────
    class GearButton : Control
    {
        public bool Open;
        bool hover;

        public GearButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Theme.Bg;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Theme.Bg);
            float h = Height - 1;
            using (var path = GaugeCard.RoundRect(new RectangleF(0, 0, Width - 1, h), h * 0.3f))
            using (var br = new SolidBrush(hover ? Theme.CardHover : Theme.Card))
                g.FillPath(br, path);
            Color ic = hover || Open ? Theme.Text : Theme.Soft;
            float lw = Math.Max(1.6f, h * 0.06f);
            using (var p = new Pen(ic, lw) { StartCap = LineCap.Round, EndCap = LineCap.Round })
            using (var br = new SolidBrush(ic))
            {
                if (Open)
                {
                    g.DrawLine(p, h * 0.32f, h * 0.32f, h * 0.68f, h * 0.68f);
                    g.DrawLine(p, h * 0.68f, h * 0.32f, h * 0.32f, h * 0.68f);
                }
                else
                {
                    float[] knobs = { 0.64f, 0.38f, 0.58f };
                    for (int i = 0; i < 3; i++)
                    {
                        float y = h * (0.32f + 0.18f * i);
                        g.DrawLine(p, h * 0.25f, y, h * 0.75f, y);
                        float r = h * 0.075f, x = h * knobs[i];
                        using (var bg = new SolidBrush(hover ? Theme.CardHover : Theme.Card))
                            g.FillEllipse(bg, x - r - 2, y - r - 2, 2 * r + 4, 2 * r + 4);
                        g.FillEllipse(br, x - r, y - r, 2 * r, 2 * r);
                    }
                }
            }
        }
    }

    // ───────────────────────── топ процессов ─────────────────────────
    class ProcInfo
    {
        public string Name = "";
        public float Cpu, MemMb;
    }

    class ProcData
    {
        public List<ProcInfo> TopCpu = new List<ProcInfo>();
        public List<ProcInfo> TopMem = new List<ProcInfo>();
        public bool CpuReady;
    }

    class ProcessSampler
    {
        Dictionary<int, double> prev = new Dictionary<int, double>();
        DateTime prevTime = DateTime.MinValue;

        public void Reset() { prev = new Dictionary<int, double>(); prevTime = DateTime.MinValue; }

        public ProcData Sample()
        {
            DateTime now = DateTime.UtcNow;
            double elapsed = prevTime == DateTime.MinValue ? 0 : (now - prevTime).TotalMilliseconds;
            var cur = new Dictionary<int, double>();
            var agg = new Dictionary<string, ProcInfo>();

            foreach (var p in Process.GetProcesses())
            {
                try
                {
                    int pid = p.Id;
                    if (pid == 0) continue;
                    string name = p.ProcessName;
                    float mem = 0;
                    try { mem = p.WorkingSet64 / 1048576f; } catch (Exception) { }
                    float cpu = 0;
                    try
                    {
                        double ms = p.TotalProcessorTime.TotalMilliseconds;
                        cur[pid] = ms;
                        double before;
                        if (elapsed > 0 && prev.TryGetValue(pid, out before))
                            cpu = (float)Math.Max(0, (ms - before) / (elapsed * Environment.ProcessorCount) * 100.0);
                    }
                    catch (Exception) { }

                    ProcInfo pi;
                    if (!agg.TryGetValue(name, out pi)) { pi = new ProcInfo { Name = name }; agg[name] = pi; }
                    pi.Cpu += cpu;
                    pi.MemMb += mem;
                }
                catch (Exception) { }
                finally { p.Dispose(); }
            }
            prev = cur;
            prevTime = now;

            var all = new List<ProcInfo>(agg.Values);
            var d = new ProcData { CpuReady = elapsed > 0 };
            all.Sort(delegate (ProcInfo a, ProcInfo b) { return b.Cpu.CompareTo(a.Cpu); });
            d.TopCpu = all.GetRange(0, Math.Min(5, all.Count));
            foreach (var x in d.TopCpu) x.Cpu = Math.Min(100f, x.Cpu);
            var byMem = new List<ProcInfo>(all);
            byMem.Sort(delegate (ProcInfo a, ProcInfo b) { return b.MemMb.CompareTo(a.MemMb); });
            d.TopMem = byMem.GetRange(0, Math.Min(5, byMem.Count));
            return d;
        }
    }

    class ProcessCard : Control
    {
        public bool ByCpu = true;
        ProcData data;
        Font fTitle, fRow, fTab;
        RectangleF tabCpu, tabMem;

        static readonly KeyValuePair<float, Color>[] LoadStops = new[]
        {
            new KeyValuePair<float, Color>(0, ColorTranslator.FromHtml("#3ddc97")),
            new KeyValuePair<float, Color>(25, ColorTranslator.FromHtml("#3ddc97")),
            new KeyValuePair<float, Color>(50, ColorTranslator.FromHtml("#f5d547")),
            new KeyValuePair<float, Color>(75, ColorTranslator.FromHtml("#ff9f43")),
            new KeyValuePair<float, Color>(100, ColorTranslator.FromHtml("#ff4d5e")),
        };

        public ProcessCard()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Theme.Bg;
        }

        public void SetData(ProcData d)
        {
            if (!ReferenceEquals(d, data)) { data = d; Invalidate(); }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            float u = Math.Max(0.3f, Height / 174f);
            if (fTitle != null) { fTitle.Dispose(); fRow.Dispose(); fTab.Dispose(); }
            fTitle = new Font("Segoe UI", 11.5f * u, FontStyle.Bold, GraphicsUnit.Pixel);
            fRow = new Font("Segoe UI", 12.5f * u, FontStyle.Regular, GraphicsUnit.Pixel);
            fTab = new Font("Segoe UI", 11f * u, FontStyle.Bold, GraphicsUnit.Pixel);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Cursor = (tabCpu.Contains(e.X, e.Y) || tabMem.Contains(e.X, e.Y)) ? Cursors.Hand : Cursors.Default;
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (tabCpu.Contains(e.X, e.Y)) { ByCpu = true; Invalidate(); }
            else if (tabMem.Contains(e.X, e.Y)) { ByCpu = false; Invalidate(); }
        }

        static string MemText(float mb)
        {
            return mb >= 1024f ? (mb / 1024f).ToString("0.0") + " " + L.T("gb") : ((int)Math.Round(mb)).ToString() + " " + L.T("mb");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (fTitle == null) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Bg);
            float u = Height / 174f, pad = 18 * u;

            using (var path = GaugeCard.RoundRect(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 16 * u))
            {
                using (var br = new SolidBrush(Theme.Card)) g.FillPath(br, path);
                using (var pn = new Pen(Theme.Border, 1f)) g.DrawPath(pn, path);
            }

            using (var near = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
            using (var mid = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
            using (var far = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
            using (var ell = new StringFormat
            {
                Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap
            })
            {
                using (var br = new SolidBrush(Theme.Soft))
                    g.DrawString(L.T("proc.title"), fTitle, br, new RectangleF(pad, 12 * u, 200 * u, 22 * u), near);

                // вкладки
                string t1 = "CPU", t2 = L.T("proc.tab.mem");
                float w2 = g.MeasureString(t2, fTab).Width + 6 * u, w1 = g.MeasureString(t1, fTab).Width + 6 * u;
                float th = 22 * u, ty = 12 * u;
                tabMem = new RectangleF(Width - pad - w2 - 8 * u, ty, w2 + 8 * u, th);
                tabCpu = new RectangleF(tabMem.X - 6 * u - (w1 + 8 * u), ty, w1 + 8 * u, th);
                for (int i = 0; i < 2; i++)
                {
                    var r = i == 0 ? tabCpu : tabMem;
                    bool active = (i == 0) == ByCpu;
                    if (active)
                        using (var p = GaugeCard.RoundRect(r, th / 2))
                        using (var br = new SolidBrush(Theme.CardHover))
                        using (var pn = new Pen(Theme.Border))
                        {
                            g.FillPath(br, p);
                            g.DrawPath(pn, p);
                        }
                    using (var br = new SolidBrush(active ? Theme.Text : Theme.Muted))
                        g.DrawString(i == 0 ? t1 : t2, fTab, br, r, mid);
                }

                // строки
                var list = data == null ? null : (ByCpu ? data.TopCpu : data.TopMem);
                if (data == null || (ByCpu && !data.CpuReady) || list == null || list.Count == 0)
                {
                    using (var br = new SolidBrush(Theme.Muted))
                        g.DrawString(L.T("proc.wait"), fRow, br, new RectangleF(0, 40 * u, Width, 120 * u), mid);
                    return;
                }

                float max = 0.0001f;
                foreach (var pi in list) max = Math.Max(max, ByCpu ? pi.Cpu : pi.MemMb);
                float nameW = Math.Min(Width * 0.38f, 170 * u), valW = 78 * u;
                float barX = pad + nameW + 8 * u, barW = Width - pad - valW - 8 * u - barX;

                for (int i = 0; i < list.Count; i++)
                {
                    var pi = list[i];
                    float y = 42 * u + i * 25 * u;
                    float v = ByCpu ? pi.Cpu : pi.MemMb;
                    using (var br = new SolidBrush(Theme.Soft))
                        g.DrawString(pi.Name, fRow, br, new RectangleF(pad, y, nameW, 22 * u), ell);

                    if (barW > 20 * u)
                    {
                        float bh = 5 * u, by = y + (22 * u - bh) / 2;
                        using (var tp = GaugeCard.RoundRect(new RectangleF(barX, by, barW, bh), bh / 2))
                        using (var br = new SolidBrush(Theme.Track))
                            g.FillPath(br, tp);
                        float fw = Math.Max(bh, barW * (v / max));
                        Color col = ByCpu ? Theme.Lerp(LoadStops, pi.Cpu) : Theme.Blue;
                        using (var fp = GaugeCard.RoundRect(new RectangleF(barX, by, fw, bh), bh / 2))
                        using (var br = new SolidBrush(col))
                            g.FillPath(br, fp);
                    }
                    using (var br = new SolidBrush(Theme.Text))
                        g.DrawString(ByCpu ? pi.Cpu.ToString("0.0") + " %" : MemText(pi.MemMb), fRow, br,
                            new RectangleF(Width - pad - valW, y, valW, 22 * u), far);
                }
            }
        }
    }

    // ───────────────────────── мини-окно ─────────────────────────
    class MiniForm : Form
    {
        public event EventHandler CloseRequested, OpenMainRequested, Moved;
        Snapshot d;
        bool hover, dragging;
        Point dragStart;
        readonly float s;
        readonly Font fLab, fVal, fX;
        RectangleF closeRect;
        ToolStripItem miOpen, miClose;

        public MiniForm(float scale)
        {
            s = scale;
            Text = "System Monitor Mini";
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            BackColor = Theme.Bg;
            DoubleBuffered = true;
            ClientSize = new Size((int)(270 * s), (int)(62 * s));
            fLab = new Font("Segoe UI", 10.5f * s, FontStyle.Bold, GraphicsUnit.Pixel);
            fVal = new Font("Segoe UI", 24f * s, FontStyle.Bold, GraphicsUnit.Pixel);
            fX = new Font("Segoe UI", 13f * s, FontStyle.Regular, GraphicsUnit.Pixel);
            using (var p = GaugeCard.RoundRect(new RectangleF(0, 0, Width, Height), 15 * s))
                Region = new Region(p);

            var menu = new ContextMenuStrip();
            miOpen = menu.Items.Add(L.T("mini.open"), null, delegate { if (OpenMainRequested != null) OpenMainRequested(this, EventArgs.Empty); });
            miClose = menu.Items.Add(L.T("mini.close"), null, delegate { if (CloseRequested != null) CloseRequested(this, EventArgs.Empty); });
            ContextMenuStrip = menu;
        }

        protected override bool ShowWithoutActivation { get { return true; } }

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= 0x80;   // WS_EX_TOOLWINDOW: не показывать в Alt+Tab
                return cp;
            }
        }

        public void UpdateTexts()
        {
            miOpen.Text = L.T("mini.open");
            miClose.Text = L.T("mini.close");
            Invalidate();
        }

        public void SetData(Snapshot snap)
        {
            d = snap;
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e) { hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button != MouseButtons.Left) return;
            if (closeRect.Contains(e.X, e.Y)) { if (CloseRequested != null) CloseRequested(this, EventArgs.Empty); return; }
            dragging = true;
            dragStart = e.Location;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (dragging) Location = new Point(Left + e.X - dragStart.X, Top + e.Y - dragStart.Y);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (dragging) { dragging = false; if (Moved != null) Moved(this, EventArgs.Empty); }
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            base.OnDoubleClick(e);
            if (OpenMainRequested != null) OpenMainRequested(this, EventArgs.Empty);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            g.Clear(Theme.Bg);

            using (var path = GaugeCard.RoundRect(new RectangleF(0.5f, 0.5f, Width - 2, Height - 2), 15 * s))
            {
                using (var br = new SolidBrush(Theme.Card)) g.FillPath(br, path);
                using (var pn = new Pen(Theme.Border, 1f)) g.DrawPath(pn, path);
            }

            string[] labels = { "CPU", "GPU", "RAM" };
            float?[] vals = { d == null ? null : d.CpuTemp, d == null ? null : d.GpuTemp, d == null ? (float?)null : d.RamPercent };
            string[] units = { "°", "°", "%" };
            float pad = 10 * s, colW = (Width - pad * 2) / 3f;

            using (var c = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
            {
                for (int i = 0; i < 3; i++)
                {
                    float x = pad + i * colW;
                    if (i > 0)
                        using (var pn = new Pen(Theme.Border))
                            g.DrawLine(pn, x, 12 * s, x, Height - 12 * s);

                    bool has = vals[i].HasValue;
                    Color col = Theme.Muted;
                    if (has) col = i == 2 ? Theme.Lerp(Theme.RamStops, vals[i].Value) : Theme.Lerp(Theme.TempStops, vals[i].Value);
                    using (var br = new SolidBrush(Theme.Muted))
                        g.DrawString(labels[i], fLab, br, new RectangleF(x, 8 * s, colW, 14 * s), c);
                    using (var br = new SolidBrush(col))
                        g.DrawString(has ? ((int)Math.Round(vals[i].Value)).ToString() + units[i] : "—", fVal, br,
                            new RectangleF(x, 21 * s, colW, 36 * s), c);
                }
            }

            closeRect = new RectangleF(Width - 22 * s, 3 * s, 18 * s, 18 * s);
            if (hover)
                using (var br = new SolidBrush(Theme.Muted))
                using (var c = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("×", fX, br, closeRect, c);
        }
    }

    // ───────────────────────── главное окно ─────────────────────────
    class MainForm : Form
    {
        [DllImport("dwmapi.dll")]
        static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int value, int size);
        [DllImport("user32.dll")]
        static extern bool DestroyIcon(IntPtr handle);

        readonly SensorReader sensors;
        readonly Settings settings;
        readonly GaugeCard cpu, ram, freq, gpu, disk, fan, batt;
        readonly string[] cardKeys = { "Cpu", "Ram", "Freq", "Gpu", "Disk", "Fan", "Battery" };
        readonly GaugeCard[] cardCtrls;
        readonly GearButton gear;
        readonly ProcessCard procCard;
        readonly ProcessSampler sampler = new ProcessSampler();
        volatile ProcData procs;
        int procTick;
        readonly AutoResetEvent wake = new AutoResetEvent(false);
        volatile bool windowActive = true;
        bool shownOnce;
        volatile bool miniOn;
        MiniForm mini;
        ToolStripItem trayOpen, trayMini, trayExit;
        Label head1, head2, langLabel;
        SegmentedControl langCtl;
        string lastStatus = "", lastTip = "";
        readonly List<Control> settingControls = new List<Control>();
        readonly Dictionary<string, ToggleSwitch> switches = new Dictionary<string, ToggleSwitch>();
        readonly System.Windows.Forms.Timer frame = new System.Windows.Forms.Timer { Interval = 33 };
        readonly System.Windows.Forms.Timer slow = new System.Windows.Forms.Timer { Interval = 1000 };
        readonly Thread worker;
        readonly NotifyIcon tray;
        Icon trayIcon;
        string trayKey = "";
        volatile Snapshot data;
        volatile bool running = true;
        bool settingsOpen;
        bool exiting;
        readonly float s;
        float freqMax = 5000f, fanMax = 3000f;
        Font fHead, fStatus, fHint;

        public MainForm()
        {
            using (var g = CreateGraphics()) s = g.DpiX / 96f;

            Text = "System Monitor";
            BackColor = Theme.Bg;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            DoubleBuffered = true;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) { }

            fHead = new Font("Segoe UI", 18 * s, FontStyle.Bold, GraphicsUnit.Pixel);
            fStatus = new Font("Segoe UI", 13 * s, FontStyle.Regular, GraphicsUnit.Pixel);
            fHint = new Font("Segoe UI", 15 * s, FontStyle.Regular, GraphicsUnit.Pixel);

            settings = Settings.Load();
            L.Set(settings.Lang);
            sensors = new SensorReader();

            cpu = new GaugeCard { Title = "", Unit = "°C", Max = 110, Stops = Theme.TempStops };
            ram = new GaugeCard { Title = "", Unit = "", Max = 100, Stops = Theme.RamStops };
            freq = new GaugeCard
            {
                Title = "", Unit = "", Max = freqMax, Stops = Theme.FreqStops, StopsAreFraction = true,
                Format = delegate (float v) { return (v / 1000f).ToString("0.0"); }
            };
            gpu = new GaugeCard { Title = "", Unit = "°C", Max = 110, Stops = Theme.TempStops };
            disk = new GaugeCard { Title = "", Unit = "°C", Max = 90, Stops = Theme.DiskStops };
            fan = new GaugeCard { Title = "", Unit = "", Max = fanMax, Stops = Theme.FanStops, StopsAreFraction = true };
            batt = new GaugeCard { Title = "", Unit = "", Max = 100, Stops = Theme.BattStops };
            cardCtrls = new[] { cpu, ram, freq, gpu, disk, fan, batt };
            foreach (var c in cardCtrls) Controls.Add(c);
            procCard = new ProcessCard();
            Controls.Add(procCard);

            gear = new GearButton();
            gear.Click += delegate { ToggleSettings(); };
            Controls.Add(gear);

            BuildSettingsControls();

            // значок в трее
            var menu = new ContextMenuStrip();
            trayOpen = menu.Items.Add("", null, delegate { RestoreFromTray(); });
            trayMini = menu.Items.Add("", null, delegate { ToggleMiniFromMenu(); });
            trayExit = menu.Items.Add("", null, delegate { exiting = true; Close(); });
            tray = new NotifyIcon { Text = "System Monitor", ContextMenuStrip = menu, Visible = settings.Tray };
            tray.Icon = Icon ?? SystemIcons.Application;
            tray.MouseClick += delegate (object o, MouseEventArgs ev)
            {
                if (ev.Button == MouseButtons.Left) RestoreFromTray();
            };

            TopMost = settings.TopMost;
            ApplyTexts();
            ApplyLayout();
            // PREVIEW_HOOK

            frame.Tick += delegate
            {
                bool any = false;
                foreach (var c in cardCtrls) if (c.Visible && c.Tick()) any = true;
                if (!any) frame.Stop();   // ничего не движется: таймер спит
            };
            slow.Tick += delegate { Refresh2(); };
            frame.Start();
            slow.Start();

            worker = new Thread(Work) { IsBackground = true };
            worker.Start();
        }

        // ───── настройки ─────
        void BuildSettingsControls()
        {
            string[] keys = { "Cpu", "Ram", "Freq", "Gpu", "Disk", "Fan", "Battery", "Procs", "Tray", "TopMost", "Mini" };
            int margin = (int)(20 * s), cw = (int)(360 * s);

            Func<int, Label> heading = delegate (int y)
            {
                var l = new Label
                {
                    ForeColor = Theme.Muted, BackColor = Theme.Bg, AutoSize = false,
                    Font = new Font("Segoe UI", 12 * s, FontStyle.Bold, GraphicsUnit.Pixel),
                    Bounds = new Rectangle(margin, y, cw, (int)(20 * s)), Visible = false
                };
                Controls.Add(l);
                settingControls.Add(l);
                return l;
            };

            // язык интерфейса
            langLabel = new Label
            {
                ForeColor = Theme.Soft, BackColor = Theme.Bg, AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 13 * s, FontStyle.Regular, GraphicsUnit.Pixel),
                Bounds = new Rectangle(margin, (int)(74 * s), (int)(120 * s), (int)(28 * s)), Visible = false
            };
            Controls.Add(langLabel);
            settingControls.Add(langLabel);
            langCtl = new SegmentedControl
            {
                Items = new[] { "", "English", "Русский" }, Visible = false,
                Index = settings.Lang == "en" ? 1 : (settings.Lang == "ru" ? 2 : 0),
                Bounds = new Rectangle(margin + cw - (int)(240 * s), (int)(74 * s), (int)(240 * s), (int)(28 * s))
            };
            langCtl.IndexChanged += delegate
            {
                settings.Lang = langCtl.Index == 1 ? "en" : (langCtl.Index == 2 ? "ru" : "auto");
                settings.Save();
                ApplyLanguage();
            };
            Controls.Add(langCtl);
            settingControls.Add(langCtl);

            head1 = heading((int)(120 * s));
            for (int i = 0; i < keys.Length; i++)
            {
                int y = i < 8 ? 148 + i * 34 : 458 + (i - 8) * 34;
                if (i == 8) head2 = heading((int)(430 * s));

                var sw = new ToggleSwitch
                {
                    Visible = false,
                    Bounds = new Rectangle(margin, (int)(y * s), cw, (int)(24 * s))
                };
                string key = keys[i];
                sw.SetChecked(settings.Get(key));
                sw.CheckedChanged += delegate
                {
                    settings.Set(key, sw.Checked);
                    settings.Save();
                    OnSettingChanged(key);
                };
                Controls.Add(sw);
                settingControls.Add(sw);
                switches[key] = sw;
            }
        }

        // подписи карточек и настроек на выбранном языке
        void ApplyTexts()
        {
            cpu.Title = L.T("title.cpu");
            ram.Title = L.T("title.ram"); ram.Unit = L.T("unit.ram");
            freq.Title = L.T("title.freq"); freq.Unit = L.T("unit.freq");
            gpu.Title = L.T("title.gpu");
            disk.Title = L.T("title.disk");
            fan.Title = L.T("title.fan"); fan.Unit = L.T("unit.fan");
            batt.Title = L.T("title.batt"); batt.Unit = L.T("unit.batt");
            foreach (var kv in switches) { kv.Value.Label = L.T("set." + kv.Key); kv.Value.Invalidate(); }
            head1.Text = L.T("set.head1");
            head2.Text = L.T("set.head2");
            langLabel.Text = L.T("set.lang");
            langCtl.Items[0] = L.T("lang.auto");
            langCtl.Invalidate();
            trayOpen.Text = L.T("tray.open");
            trayMini.Text = L.T("tray.mini");
            trayExit.Text = L.T("tray.exit");
        }

        void ApplyLanguage()
        {
            L.Set(settings.Lang);
            ApplyTexts();
            if (mini != null) mini.UpdateTexts();
            lastStatus = "";
            Refresh2();
            foreach (var c in cardCtrls) c.Invalidate();
            procCard.Invalidate();
            Invalidate();
        }

        void OnSettingChanged(string key)
        {
            if (key == "TopMost") TopMost = settings.TopMost;
            else if (key == "Tray") { tray.Visible = settings.Tray; if (settings.Tray) trayKey = ""; }
            else if (key == "Mini") ApplyMini();
            else ApplyLayout();
        }

        void ToggleSettings()
        {
            settingsOpen = !settingsOpen;
            gear.Open = settingsOpen;
            gear.Invalidate();
            foreach (var c in settingControls) c.Visible = settingsOpen;
            ApplyLayout();
        }

        // ───── раскладка карточек ─────
        void ApplyLayout()
        {
            var vis = new List<GaugeCard>();
            for (int i = 0; i < cardCtrls.Length; i++)
            {
                bool on = settings.Get(cardKeys[i]);
                cardCtrls[i].Visible = on && !settingsOpen;
                if (on) vis.Add(cardCtrls[i]);
            }
            int n = vis.Count;
            bool pr = settings.Procs;
            procCard.Visible = pr && !settingsOpen;
            int cols = n <= 2 ? 1 : 2;
            int rows = n == 0 ? 0 : (n + cols - 1) / cols;

            float margin = 20 * s, gap = 10 * s, top = 64 * s, footer = 48 * s, pH = 174 * s;
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            float baseH = rows * 96 * s + (pr ? pH : 0);
            int blocks = rows + (pr ? 1 : 0);
            float k = 1f;
            if (blocks > 0)
                k = Math.Min(k, (wa.Height - 70 * s - top - footer - (blocks - 1) * gap) / baseH);
            k = Math.Min(k, (wa.Width - 20 * s - margin * 2 - (cols - 1) * gap) / (cols * 360 * s));
            k = Math.Max(0.6f, k);

            int cw = (int)(360 * s * k), ch = (int)(96 * s * k), ph = (int)(pH * k);
            for (int i = 0; i < n; i++)
            {
                int r = i / cols, c = i % cols;
                vis[i].SetBounds((int)(margin + c * (cw + gap)), (int)(top + r * (ch + gap)), cw, ch);
            }

            int gridW = cols * cw + (cols - 1) * (int)gap;
            int yy = (int)(top + (rows > 0 ? rows * ch + (rows - 1) * gap : 0));
            if (pr)
            {
                if (rows > 0) yy += (int)gap;
                procCard.SetBounds((int)margin, yy, gridW, ph);
                yy += ph;
            }

            int width = Math.Max((int)(margin * 2 + gridW), (int)(400 * s));
            int height = Math.Max(yy + (int)footer, (int)((settingsOpen ? 620 : 220) * s));
            ClientSize = new Size(width, height);
            if (Right > wa.Right) Left = Math.Max(wa.Left, wa.Right - Width);
            if (Bottom > wa.Bottom) Top = Math.Max(wa.Top, wa.Bottom - Height);

            gear.SetBounds(ClientSize.Width - (int)(margin + 34 * s), (int)(15 * s), (int)(34 * s), (int)(34 * s));
            Invalidate();
        }

        // ───── трей ─────
        void RestoreFromTray()
        {
            Show();
            if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
            Activate();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (settings != null && tray != null && settings.Tray && WindowState == FormWindowState.Minimized)
                Hide();
            UpdateActive();
        }

        protected override void OnShown(EventArgs e) { base.OnShown(e); shownOnce = true; UpdateActive(); if (settings.Mini) ApplyMini(); }
        protected override void OnVisibleChanged(EventArgs e) { base.OnVisibleChanged(e); UpdateActive(); }

        // окно скрыто или свёрнуто: переходим в экономный режим
        void UpdateActive()
        {
            if (!shownOnce) return;
            bool a = Visible && WindowState != FormWindowState.Minimized;
            if (a == windowActive) return;
            windowActive = a;
            SetPace();
            if (a) { wake.Set(); frame.Start(); }
            else { frame.Stop(); TrimMemory(); }
        }

        // частота обновления: раз в секунду, если что-то видно, иначе раз в 3 секунды
        void SetPace() { slow.Interval = (windowActive || miniOn) ? 1000 : 3000; }

        void ToggleMiniFromMenu()
        {
            settings.Mini = !settings.Mini;
            settings.Save();
            switches["Mini"].SetChecked(settings.Mini);
            ApplyMini();
        }

        void ApplyMini()
        {
            if (settings.Mini)
            {
                if (mini == null)
                {
                    mini = new MiniForm(s);
                    mini.CloseRequested += delegate
                    {
                        settings.Mini = false;
                        settings.Save();
                        switches["Mini"].SetChecked(false);
                        ApplyMini();
                    };
                    mini.OpenMainRequested += delegate { RestoreFromTray(); };
                    mini.Moved += delegate { settings.MiniX = mini.Left; settings.MiniY = mini.Top; settings.Save(); };

                    Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                    Point p = new Point(wa.Right - mini.Width - (int)(20 * s), wa.Bottom - mini.Height - (int)(20 * s));
                    if (settings.MiniX >= 0)
                        foreach (var sc in Screen.AllScreens)
                            if (sc.WorkingArea.Contains(settings.MiniX + 10, settings.MiniY + 10))
                                p = new Point(settings.MiniX, settings.MiniY);
                    mini.Location = p;
                }
                miniOn = true;
                var d = data;
                if (d != null) mini.SetData(d);
                mini.Show();
            }
            else
            {
                miniOn = false;
                if (mini != null) mini.Hide();
            }
            SetPace();
            wake.Set();
        }

        [DllImport("kernel32.dll")]
        static extern bool SetProcessWorkingSetSize(IntPtr proc, IntPtr min, IntPtr max);

        static void TrimMemory()
        {
            try
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
                using (var p = Process.GetCurrentProcess())
                    SetProcessWorkingSetSize(p.Handle, (IntPtr)(-1), (IntPtr)(-1));
            }
            catch (Exception) { }
        }

        void UpdateTray(Snapshot d)
        {
            if (!settings.Tray) return;
            string txt; Color c;
            if (d.CpuTemp.HasValue)
            {
                txt = ((int)Math.Round(d.CpuTemp.Value)).ToString();
                c = Theme.Lerp(Theme.TempStops, d.CpuTemp.Value);
            }
            else
            {
                txt = ((int)Math.Round(d.RamPercent)).ToString();
                c = Theme.Lerp(Theme.RamStops, d.RamPercent);
            }
            string key = txt + c.ToArgb();
            if (key != trayKey)
            {
                trayKey = key;
                var old = trayIcon;
                try
                {
                    trayIcon = MakeTrayIcon(txt, c);
                    tray.Icon = trayIcon;
                    if (old != null) old.Dispose();
                }
                catch (Exception) { }
            }

            var parts = new List<string>();
            if (d.CpuTemp.HasValue) parts.Add(string.Format("CPU {0:0} °C", d.CpuTemp.Value));
            if (d.GpuTemp.HasValue) parts.Add(string.Format("GPU {0:0} °C", d.GpuTemp.Value));
            parts.Add(string.Format("RAM {0:0} %", d.RamPercent));
            if (d.CpuClockMhz.HasValue) parts.Add(string.Format("{0:0.0} {1}", d.CpuClockMhz.Value / 1000f, L.T("ghz")));
            string tip = string.Join(" · ", parts.ToArray());
            if (tip.Length > 63) tip = tip.Substring(0, 63);
            if (tip != lastTip) { lastTip = tip; try { tray.Text = tip; } catch (Exception) { } }
        }

        Icon MakeTrayIcon(string text, Color c)
        {
            using (var bmp = new Bitmap(32, 32))
            {
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    g.Clear(Color.Transparent);
                    using (var path = GaugeCard.RoundRect(new RectangleF(0, 0, 31, 31), 8))
                    using (var br = new SolidBrush(c))
                        g.FillPath(br, path);
                    float px = text.Length >= 3 ? 17f : 23f;
                    using (var f = new Font("Segoe UI", px, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var br = new SolidBrush(Theme.Bg))
                    using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                        g.DrawString(text, f, br, new RectangleF(-2, 0, 36, 33), sf);
                }
                IntPtr h = bmp.GetHicon();
                try { return (Icon)Icon.FromHandle(h).Clone(); }
                finally { DestroyIcon(h); }
            }
        }

        // ───── обновление данных ─────
        void Work()
        {
            while (running)
            {
                bool active = windowActive, mo = miniOn;
                try
                {
                    if (active || mo) sensors.Apply(settings.Gpu || settings.Fan || mo, settings.Disk, settings.Fan);
                    data = sensors.Read(active, mo || settings.Gpu);

                    if (settings.Procs && active)
                    {
                        if (procTick++ % 3 == 0) procs = sampler.Sample();   // раз в 3 секунды
                    }
                    else if (procs != null || procTick != 0) { procs = null; sampler.Reset(); procTick = 0; }
                }
                catch (Exception) { }
                wake.WaitOne((active || mo) ? 1000 : 3000);
            }
        }

        static string Pct(float? v) { return v.HasValue ? ((int)Math.Round(v.Value)).ToString() : "—"; }

        void Refresh2()
        {
            var d = data;
            if (d == null) return;
            if (miniOn && mini != null) mini.SetData(d);
            UpdateTray(d);
            if (!windowActive) return;   // окно скрыто: карточки не трогаем

            cpu.SetData(d.CpuTemp, d.CpuName);
            ram.SetData(d.RamPercent, string.Format("{0:0.0} / {1:0.0} {2}", d.RamUsedGb, d.RamTotalGb, L.T("gb")));

            if (d.CpuClockMhz.HasValue)
            {
                freqMax = Math.Max(freqMax, (float)Math.Ceiling(d.CpuClockMhz.Value / 500f) * 500f);
                freq.Max = freqMax;
            }
            freq.SetData(d.CpuClockMhz, d.CpuPower.HasValue
                ? string.Format(L.T("sub.power"), d.CpuPower.Value)
                : L.T("sub.power.none"));

            gpu.SetData(d.GpuTemp, d.GpuName,
                d.GpuLoad.HasValue ? string.Format(L.T("sub.load"), Pct(d.GpuLoad)) : "");

            disk.SetData(d.DiskTemp, d.DiskName,
                d.DiskUsed.HasValue ? string.Format(L.T("sub.used"), Pct(d.DiskUsed)) : "");

            if (d.FanRpm.HasValue)
            {
                fanMax = Math.Max(fanMax, (float)Math.Ceiling(d.FanRpm.Value / 1000f) * 1000f);
                fan.Max = fanMax;
            }
            fan.SetData(d.FanRpm, string.IsNullOrEmpty(d.FanName) ? L.T("sub.fan.none") : d.FanName);

            batt.SetData(d.BattPercent, BattText(d));
            procCard.SetData(procs);
            frame.Start();   // анимация сама остановится, когда всё доедет

            bool ok;
            string st = StatusText(out ok);
            if (st != lastStatus)
            {
                lastStatus = st;
                Invalidate(new Rectangle(0, ClientSize.Height - (int)(60 * s), ClientSize.Width, (int)(60 * s)));
            }
        }

        static string BattText(Snapshot d)
        {
            switch (d.BattKind)
            {
                case 1: return L.T("batt.none");
                case 2: return L.T("batt.nodata");
                case 3: return L.T("batt.charging");
                case 4: return L.T("batt.full");
                case 5: return L.T("batt.plugged");
                case 6:
                    {
                        string txt = L.T("batt.onbatt");
                        if (d.BattRemainSec > 0)
                            txt += string.Format(L.T("batt.left"), d.BattRemainSec / 3600, (d.BattRemainSec % 3600) / 60);
                        return txt;
                    }
                case 7: return L.T("batt.err");
            }
            return "";
        }

        string StatusText(out bool ok)
        {
            var d = data;
            ok = sensors.Ok;
            string text = ok ? L.T("status.ok") : string.Format(L.T("sensors.fail"), sensors.Error);
            if (ok && d != null && d.CpuTemp == null && (settings.Cpu || settings.Freq))
            {
                ok = false;
                text = L.T("status.nocpu");
            }
            return text;
        }

        // ───── рисование окна ─────
        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int margin = (int)(20 * s);

            using (var br = new SolidBrush(Theme.Text))
                g.DrawString("SYSTEM MONITOR", fHead, br, margin, 18 * s);

            if (settingsOpen)
                using (var br = new SolidBrush(Theme.Muted))
                using (var sf = new StringFormat { Alignment = StringAlignment.Far })
                    g.DrawString(L.T("set.title"), fStatus, br,
                        new RectangleF(0, 25 * s, gear.Left - 14 * s, 24 * s), sf);

            bool anyCard = settings.Procs;
            foreach (var c in cardCtrls) if (settings.Get(cardKeys[Array.IndexOf(cardCtrls, c)])) anyCard = true;
            if (!anyCard && !settingsOpen)
                using (var br = new SolidBrush(Theme.Muted))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString(L.T("hint.none"), fHint, br,
                        new RectangleF(0, 80 * s, ClientSize.Width, 120 * s), sf);

            bool ok;
            string text = StatusText(out ok);
            Color col = ok ? Theme.Green : Theme.Orange;
            float y = ClientSize.Height - 36 * s;
            using (var br = new SolidBrush(col))
                g.FillEllipse(br, margin, y + 6 * s, 10 * s, 10 * s);
            using (var br = new SolidBrush(Theme.Muted))
                g.DrawString(text, fStatus, br, new RectangleF(margin + 18 * s, y + 1 * s, ClientSize.Width - margin * 2 - 18 * s, 22 * s));
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try { int on = 1; DwmSetWindowAttribute(Handle, 20, ref on, 4); } catch (Exception) { }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            running = false;
            wake.Set();
            try { if (mini != null) { mini.Close(); mini.Dispose(); } } catch (Exception) { }
            frame.Stop(); slow.Stop();
            try { tray.Visible = false; tray.Dispose(); } catch (Exception) { }
            sensors.Close();
            base.OnFormClosing(e);
        }
    }

    // ───────────────────────── точка входа ─────────────────────────
    static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [StructLayout(LayoutKind.Sequential)]
        struct PROCESS_POWER_THROTTLING_STATE { public uint Version, ControlMask, StateMask; }

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetProcessInformation(IntPtr hProcess, int infoClass, ref PROCESS_POWER_THROTTLING_STATE info, int size);

        // «Эко-режим» Windows 10/11: процесс работает на энергоэффективных ядрах и реже будит процессор
        static void LowImpact()
        {
            try { using (var p = Process.GetCurrentProcess()) p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch (Exception) { }
            try
            {
                var st = new PROCESS_POWER_THROTTLING_STATE { Version = 1, ControlMask = 1, StateMask = 1 };
                using (var p = Process.GetCurrentProcess())
                    SetProcessInformation(p.Handle, 4, ref st, Marshal.SizeOf(typeof(PROCESS_POWER_THROTTLING_STATE)));
            }
            catch (Exception) { }
        }

        static bool IsAdmin()
        {
            using (var id = WindowsIdentity.GetCurrent())
                return new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
        }

        [STAThread]
        static void Main()
        {
#if !TESTUI
            // датчикам нужны права администратора: перезапускаемся с запросом UAC
            if (!IsAdmin())
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = Application.ExecutablePath,
                        UseShellExecute = true,
                        Verb = "runas"
                    });
                }
                catch (Exception) { }
                return;
            }
#endif
            try { SetProcessDPIAware(); } catch (Exception) { }
            LowImpact();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}
