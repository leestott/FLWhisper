# Test Runner Script for Foundry Whisper Sample
# This script runs all tests and generates a coverage report

param(
    [switch]$Coverage,
    [switch]$Verbose,
    [string]$Filter = ""
)

Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Foundry Whisper Sample - Test Runner" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""

# Change to tests directory
$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
$testsPath = Join-Path $scriptPath "FoundryWhisperSample.Tests"

if (-not (Test-Path $testsPath)) {
    Write-Host "❌ Tests directory not found: $testsPath" -ForegroundColor Red
    exit 1
}

Set-Location $testsPath

# Build the test project
Write-Host "📦 Building test project..." -ForegroundColor Yellow
$buildResult = dotnet build --configuration Release
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    exit 1
}
Write-Host "✅ Build successful" -ForegroundColor Green
Write-Host ""

# Run tests
Write-Host "🧪 Running tests..." -ForegroundColor Yellow

$testArgs = @("test", "--no-build", "--configuration", "Release")

if ($Verbose) {
    $testArgs += "--verbosity", "detailed"
}

if ($Filter) {
    $testArgs += "--filter", $Filter
}

if ($Coverage) {
    Write-Host "📊 Collecting code coverage..." -ForegroundColor Yellow
    $testArgs += "--collect:XPlat Code Coverage"
}

& dotnet $testArgs

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "✅ All tests passed!" -ForegroundColor Green
} else {
    Write-Host ""
    Write-Host "❌ Some tests failed!" -ForegroundColor Red
    exit 1
}

# Generate coverage report if requested
if ($Coverage) {
    Write-Host ""
    Write-Host "📊 Generating coverage report..." -ForegroundColor Yellow
    
    # Check if reportgenerator is installed
    $reportGen = Get-Command reportgenerator -ErrorAction SilentlyContinue
    if (-not $reportGen) {
        Write-Host "Installing ReportGenerator tool..." -ForegroundColor Yellow
        dotnet tool install -g dotnet-reportgenerator-globaltool
    }
    
    $coverageFile = Get-ChildItem -Path "TestResults" -Filter "coverage.cobertura.xml" -Recurse | Select-Object -First 1
    
    if ($coverageFile) {
        $reportPath = Join-Path $testsPath "TestResults\CoverageReport"
        reportgenerator -reports:$coverageFile.FullName -targetdir:$reportPath -reporttypes:Html
        
        Write-Host "✅ Coverage report generated at: $reportPath" -ForegroundColor Green
        Write-Host "   Open index.html in a browser to view" -ForegroundColor Cyan
    } else {
        Write-Host "⚠️  Coverage file not found" -ForegroundColor Yellow
    }
}

Write-Host ""
Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Test run completed!" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
