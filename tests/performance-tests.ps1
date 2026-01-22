# Performance Test Script
# Measures transcription performance with various audio files

param(
    [string]$BaseUrl = "http://localhost:5192",
    [int]$Iterations = 3
)

Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Foundry Whisper - Performance Tests" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""

$sampleAudioDir = Join-Path (Split-Path (Split-Path $PSScriptRoot)) "sample_audio\SarahDemo"

if (-not (Test-Path $sampleAudioDir)) {
    Write-Host "❌ Sample audio directory not found: $sampleAudioDir" -ForegroundColor Red
    exit 1
}

# Get all sample audio files
$audioFiles = Get-ChildItem -Path $sampleAudioDir -Filter "*.wav" | Sort-Object Length

Write-Host "Found $($audioFiles.Count) audio files" -ForegroundColor Yellow
Write-Host ""

$results = @()

foreach ($file in $audioFiles) {
    Write-Host "Testing: $($file.Name)" -ForegroundColor Cyan
    Write-Host "  Size: $([math]::Round($file.Length / 1MB, 2)) MB" -ForegroundColor Gray
    
    $times = @()
    
    for ($i = 1; $i -le $Iterations; $i++) {
        Write-Host "  Iteration $i/$Iterations..." -NoNewline -ForegroundColor Gray
        
        $stopwatch = [System.Diagnostics.Stopwatch]::StartNew()
        
        try {
            $response = curl.exe -s -w "\n%{http_code}" `
                -F "file=@$($file.FullName)" `
                -F "format=text" `
                "$BaseUrl/v1/audio/transcriptions"
            
            $stopwatch.Stop()
            $statusCode = $response[-1]
            
            if ($statusCode -eq "200") {
                $elapsed = $stopwatch.Elapsed.TotalSeconds
                $times += $elapsed
                Write-Host " ✅ $([math]::Round($elapsed, 2))s" -ForegroundColor Green
            } else {
                Write-Host " ❌ Status: $statusCode" -ForegroundColor Red
            }
        }
        catch {
            $stopwatch.Stop()
            Write-Host " ❌ Error: $($_.Exception.Message)" -ForegroundColor Red
        }
    }
    
    if ($times.Count -gt 0) {
        $avgTime = ($times | Measure-Object -Average).Average
        $minTime = ($times | Measure-Object -Minimum).Minimum
        $maxTime = ($times | Measure-Object -Maximum).Maximum
        
        $results += [PSCustomObject]@{
            FileName = $file.Name
            SizeMB = [math]::Round($file.Length / 1MB, 2)
            AvgTime = [math]::Round($avgTime, 2)
            MinTime = [math]::Round($minTime, 2)
            MaxTime = [math]::Round($maxTime, 2)
            Iterations = $times.Count
        }
        
        Write-Host "  Average: $([math]::Round($avgTime, 2))s | Min: $([math]::Round($minTime, 2))s | Max: $([math]::Round($maxTime, 2))s" -ForegroundColor Yellow
    }
    
    Write-Host ""
}

# Display summary table
Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Performance Summary" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""

$results | Format-Table -AutoSize

# Calculate throughput
Write-Host ""
Write-Host "Key Metrics:" -ForegroundColor Cyan
$totalSize = ($results | Measure-Object -Property SizeMB -Sum).Sum
$totalTime = ($results | Measure-Object -Property AvgTime -Sum).Sum
$throughput = $totalSize / $totalTime

Write-Host "  Total Data Processed: $([math]::Round($totalSize, 2)) MB" -ForegroundColor Yellow
Write-Host "  Total Processing Time: $([math]::Round($totalTime, 2)) seconds" -ForegroundColor Yellow
Write-Host "  Average Throughput: $([math]::Round($throughput, 2)) MB/s" -ForegroundColor Yellow

# Find fastest and slowest
$fastest = $results | Sort-Object AvgTime | Select-Object -First 1
$slowest = $results | Sort-Object AvgTime -Descending | Select-Object -First 1

Write-Host ""
Write-Host "  Fastest: $($fastest.FileName) ($($fastest.AvgTime)s)" -ForegroundColor Green
Write-Host "  Slowest: $($slowest.FileName) ($($slowest.AvgTime)s)" -ForegroundColor Red

Write-Host ""
Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Performance test completed!" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
