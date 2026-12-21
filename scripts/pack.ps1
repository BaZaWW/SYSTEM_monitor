$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$bin  = Join-Path $root "bin"
$dist = Join-Path $root "dist"
$pkg  = Join-Path $dist "SystemMonitor"

if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
New-Item -ItemType Directory -Force -Path $pkg | Out-Null
Copy-Item (Join-Path $bin "*") $pkg -Recurse
Copy-Item (Join-Path $root "package\*") $pkg

Add-Type -AssemblyName System.IO.Compression.FileSystem
$zip = Join-Path $dist "SystemMonitor.zip"
# .NET сам пишет имена файлов в UTF-8: кириллица в архиве не ломается
[System.IO.Compression.ZipFile]::CreateFromDirectory($pkg, $zip, [System.IO.Compression.CompressionLevel]::Optimal, $true)
