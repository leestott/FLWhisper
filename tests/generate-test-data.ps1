# Test Data Generator
# Creates various audio files for testing edge cases

param(
    [string]$OutputPath = ".\test_data"
)

Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Test Data Generator" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""

# Create output directory
if (-not (Test-Path $OutputPath)) {
    New-Item -ItemType Directory -Path $OutputPath | Out-Null
    Write-Host "✅ Created output directory: $OutputPath" -ForegroundColor Green
} else {
    Write-Host "✅ Using existing directory: $OutputPath" -ForegroundColor Green
}

# Add System.Speech assembly for TTS
Add-Type -AssemblyName System.Speech

# Test scenarios with various characteristics
$testCases = @(
    @{
        Name = "very_short_5sec.wav"
        Text = "This is a very short test."
        Description = "5 second audio - minimum length"
    },
    @{
        Name = "normal_length_30sec.wav"
        Text = "This is a normal length medical transcription test. " * 5
        Description = "30 second audio - typical consultation"
    },
    @{
        Name = "punctuation_test.wav"
        Text = "Dr. Smith: Hello! How are you? Patient: I'm fine, thank you. What about you?"
        Description = "Testing punctuation handling"
    },
    @{
        Name = "numbers_test.wav"
        Text = "The patient's blood pressure is 120 over 80. Temperature is 98.6 degrees. Weight is 150 pounds."
        Description = "Testing number transcription"
    },
    @{
        Name = "medical_terms.wav"
        Text = "Patient presents with hypertension, diabetes mellitus, and hypercholesterolemia. Prescribing metformin and lisinopril."
        Description = "Medical terminology test"
    },
    @{
        Name = "silent_pauses.wav"
        Text = "Hello... [pause] ...how are you feeling... [pause] ...today?"
        Description = "Audio with pauses"
    },
    @{
        Name = "rapid_speech.wav"
        Text = "Quick brown fox jumps over the lazy dog pack my box with five dozen liquor jugs."
        Description = "Fast speech rate"
    }
)

Write-Host "Generating $($testCases.Count) test audio files..." -ForegroundColor Yellow
Write-Host ""

$synthesizer = New-Object System.Speech.Synthesis.SpeechSynthesizer

foreach ($testCase in $testCases) {
    $filePath = Join-Path $OutputPath $testCase.Name
    
    Write-Host "  Creating: $($testCase.Name)" -ForegroundColor Cyan
    Write-Host "    Description: $($testCase.Description)" -ForegroundColor Gray
    
    try {
        $synthesizer.SetOutputToWaveFile($filePath)
        $synthesizer.Speak($testCase.Text)
        
        $fileInfo = Get-Item $filePath
        $sizeKB = [math]::Round($fileInfo.Length / 1KB, 2)
        
        Write-Host "    ✅ Created ($sizeKB KB)" -ForegroundColor Green
    }
    catch {
        Write-Host "    ❌ Error: $($_.Exception.Message)" -ForegroundColor Red
    }
    finally {
        $synthesizer.SetOutputToNull()
    }
}

$synthesizer.Dispose()

Write-Host ""
Write-Host "=================================" -ForegroundColor Cyan
Write-Host "Test Data Generation Complete!" -ForegroundColor Cyan
Write-Host "=================================" -ForegroundColor Cyan
Write-Host ""
Write-Host "Files created in: $OutputPath" -ForegroundColor Yellow
Write-Host ""
Write-Host "Use these files for:" -ForegroundColor Cyan
Write-Host "  - Edge case testing" -ForegroundColor Gray
Write-Host "  - Performance benchmarking" -ForegroundColor Gray
Write-Host "  - Quality assurance" -ForegroundColor Gray
Write-Host "  - Regression testing" -ForegroundColor Gray
Write-Host ""

# List created files
Write-Host "Created files:" -ForegroundColor Cyan
Get-ChildItem -Path $OutputPath -Filter "*.wav" | Format-Table Name, @{Label="Size (KB)";Expression={[math]::Round($_.Length / 1KB, 2)}} -AutoSize
