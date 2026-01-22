param(
  [string]$Project = 'src/FoundryWhisperSample/FoundryWhisperSample.csproj'
)
$ErrorActionPreference = 'Stop'

Write-Host '==> Checking Foundry Local service...' -ForegroundColor Cyan
try { foundry service status | Out-Null } catch { foundry service start | Out-Null }

Write-Host '==> Ensuring Whisper model...' -ForegroundColor Cyan
try { foundry cache list | Select-String 'whisper-medium' -Quiet | Out-Null } catch {}
if (-not (foundry cache list | Select-String 'whisper-medium')) {
  foundry model add openai-whisper-medium-generic-cpu:1
}

$dotnetHome = Join-Path $env:USERPROFILE '.dotnet'
$dotnetSdk = if (Test-Path 'C:\Program Files\dotnet\dotnet.exe') { 'C:\Program Files\dotnet\dotnet.exe' } else { 'dotnet' }

function Ensure-DotNetSdk {
  param([string]$Version = '9.0.100', [string]$Dotnet = 'dotnet')
  $sdks = & $Dotnet --list-sdks 2>$null
  if ($sdks -notmatch "^$Version") {
    Write-Host "==> Installing .NET SDK $Version (arm64)..." -ForegroundColor Cyan
    $installer = Join-Path $env:TEMP 'dotnet-install.ps1'
    Invoke-WebRequest https://dot.net/v1/dotnet-install.ps1 -OutFile $installer -UseBasicParsing
    & $installer -Version $Version -InstallDir $dotnetHome
    return Join-Path $dotnetHome 'dotnet.exe'
  }
  return $Dotnet
}

$dotnetExe = Ensure-DotNetSdk -Version '9.0.100' -Dotnet $dotnetSdk
$env:DOTNET_ROOT = Split-Path $dotnetExe -Parent
$env:PATH = "$($env:DOTNET_ROOT);$env:PATH"

Write-Host '==> Starting app in new window...' -ForegroundColor Cyan
$projPath = Resolve-Path $Project
Start-Process pwsh -ArgumentList "-NoExit","-Command","`$env:DOTNET_ROOT='$($env:DOTNET_ROOT)';`$env:PATH='$($env:DOTNET_ROOT);`$env:PATH'; dotnet run --project `"$projPath`"" -WorkingDirectory (Get-Location)

Write-Host '==> Opening browser...' -ForegroundColor Cyan
Start-Process http://localhost:5000
