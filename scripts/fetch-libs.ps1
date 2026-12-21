param([string]$Version = "v0.9.6")
$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$lib  = Join-Path $root "lib"

if (Test-Path (Join-Path $lib "LibreHardwareMonitorLib.dll")) {
    Write-Host "Библиотеки уже скачаны (папка lib)."
    exit 0
}

$zip = Join-Path $root "lhm.zip"
$tmp = Join-Path $root "lhm_tmp"
$url = "https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases/download/$Version/LibreHardwareMonitor.zip"

Write-Host "Скачиваю LibreHardwareMonitor $Version ..."
$ProgressPreference = "SilentlyContinue"
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
Invoke-WebRequest -Uri $url -OutFile $zip
Expand-Archive -Path $zip -DestinationPath $tmp -Force

New-Item -ItemType Directory -Force -Path $lib | Out-Null
# нужны только библиотеки; интерфейс самого LibreHardwareMonitor нам не нужен
$skip = @("Aga.Controls.dll", "OxyPlot.dll", "OxyPlot.WindowsForms.dll", "Microsoft.Win32.TaskScheduler.dll")
Get-ChildItem $tmp -Filter *.dll | Where-Object { $skip -notcontains $_.Name } | Copy-Item -Destination $lib

Remove-Item $zip, $tmp -Recurse -Force
Write-Host "Готово."
