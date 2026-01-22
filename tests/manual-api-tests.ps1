# Manual API Test Script
# This script tests the Foundry Whisper API endpoints manually

param(
    [string]$BaseUrl = "http://localhost:5192"
)

Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Foundry Whisper API - Manual Tests" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""

$testsPassed = 0
$testsFailed = 0

function Test-Endpoint {
    param(
        [string]$Name,
        [string]$Url,
        [string]$Method = "GET",
        [hashtable]$Body = $null,
        [int]$ExpectedStatus = 200
    )
    
    Write-Host "Testing: $Name" -ForegroundColor Yellow
    Write-Host "  URL: $Method $Url" -ForegroundColor Gray
    
    try {
        $params = @{
            Uri = $Url
            Method = $Method
            ErrorAction = "Stop"
        }
        
        if ($Body) {
            $params.Body = $Body
        }
        
        $response = Invoke-WebRequest @params
        
        if ($response.StatusCode -eq $ExpectedStatus) {
            Write-Host "  ✅ PASS - Status: $($response.StatusCode)" -ForegroundColor Green
            $script:testsPassed++
            return $true
        } else {
            Write-Host "  ❌ FAIL - Expected: $ExpectedStatus, Got: $($response.StatusCode)" -ForegroundColor Red
            $script:testsFailed++
            return $false
        }
    }
    catch {
        Write-Host "  ❌ FAIL - Error: $($_.Exception.Message)" -ForegroundColor Red
        $script:testsFailed++
        return $false
    }
}

# Test 1: Health Check
Write-Host ""
Write-Host "Test Suite: Health Endpoints" -ForegroundColor Cyan
Write-Host "-----------------------------" -ForegroundColor Cyan
Test-Endpoint -Name "GET /health" -Url "$BaseUrl/health"
Test-Endpoint -Name "GET /api/health/status" -Url "$BaseUrl/api/health/status"

# Test 2: Sample Endpoints
Write-Host ""
Write-Host "Test Suite: Sample Endpoints" -ForegroundColor Cyan
Write-Host "-----------------------------" -ForegroundColor Cyan
$samplesResult = Test-Endpoint -Name "GET /api/samples" -Url "$BaseUrl/api/samples"

if ($samplesResult) {
    # Try to get the first sample
    try {
        $samples = Invoke-RestMethod -Uri "$BaseUrl/api/samples"
        if ($samples -and $samples.Count -gt 0) {
            $firstSample = $samples[0]
            Test-Endpoint -Name "GET /api/samples/$firstSample" -Url "$BaseUrl/api/samples/$firstSample"
        }
    }
    catch {
        Write-Host "  ⚠️  Could not retrieve sample list" -ForegroundColor Yellow
    }
}

# Test 3: Transcription Endpoint (requires sample audio)
Write-Host ""
Write-Host "Test Suite: Transcription Endpoint" -ForegroundColor Cyan
Write-Host "-----------------------------------" -ForegroundColor Cyan

$sampleAudioPath = Join-Path (Split-Path (Split-Path $PSScriptRoot)) "sample_audio\SarahDemo\patient_checkin_short.wav"

if (Test-Path $sampleAudioPath) {
    Write-Host "Testing: POST /v1/audio/transcriptions (text format)" -ForegroundColor Yellow
    Write-Host "  URL: POST $BaseUrl/v1/audio/transcriptions" -ForegroundColor Gray
    Write-Host "  File: $sampleAudioPath" -ForegroundColor Gray
    
    try {
        # Test with text format
        $result = curl.exe -s -w "\n%{http_code}" `
            -F "file=@$sampleAudioPath" `
            -F "format=text" `
            "$BaseUrl/v1/audio/transcriptions"
        
        $statusCode = $result[-1]
        $content = $result[0..($result.Length-2)] -join "`n"
        
        if ($statusCode -eq "200") {
            Write-Host "  ✅ PASS - Transcription successful (text format)" -ForegroundColor Green
            Write-Host "  Preview: $($content.Substring(0, [Math]::Min(100, $content.Length)))..." -ForegroundColor Gray
            $testsPassed++
        } else {
            Write-Host "  ❌ FAIL - Status: $statusCode" -ForegroundColor Red
            $testsFailed++
        }
        
        # Test with JSON format
        Write-Host ""
        Write-Host "Testing: POST /v1/audio/transcriptions (json format)" -ForegroundColor Yellow
        
        $result = curl.exe -s -w "\n%{http_code}" `
            -F "file=@$sampleAudioPath" `
            -F "format=json" `
            "$BaseUrl/v1/audio/transcriptions"
        
        $statusCode = $result[-1]
        
        if ($statusCode -eq "200") {
            Write-Host "  ✅ PASS - Transcription successful (json format)" -ForegroundColor Green
            $testsPassed++
        } else {
            Write-Host "  ❌ FAIL - Status: $statusCode" -ForegroundColor Red
            $testsFailed++
        }
    }
    catch {
        Write-Host "  ❌ FAIL - Error: $($_.Exception.Message)" -ForegroundColor Red
        $testsFailed++
    }
} else {
    Write-Host "  ⚠️  SKIP - Sample audio file not found: $sampleAudioPath" -ForegroundColor Yellow
}

# Summary
Write-Host ""
Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Test Summary" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Passed: $testsPassed" -ForegroundColor Green
Write-Host "Failed: $testsFailed" -ForegroundColor $(if ($testsFailed -gt 0) { "Red" } else { "Green" })
Write-Host "Total:  $($testsPassed + $testsFailed)" -ForegroundColor Cyan

if ($testsFailed -gt 0) {
    exit 1
} else {
    exit 0
}
