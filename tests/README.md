# Test Suite for Foundry Whisper Sample

This directory contains comprehensive tests for the Foundry Whisper Sample application.

## 🚀 Quick Start

```powershell
# 1. Run automated unit and integration tests
.\tests\run-tests.ps1

# 2. Start the application (in separate terminal)
dotnet run --project src/FoundryWhisperSample/FoundryWhisperSample.csproj

# 3. Run manual API tests (validates live endpoints)
.\tests\manual-api-tests.ps1

# 4. Run performance benchmarks
.\tests\performance-tests.ps1

# 5. Generate additional test data for edge cases
.\tests\generate-test-data.ps1
```

## 📊 Test Statistics

- **Total Automated Tests:** 23 (10 unit tests + 13 integration tests)
- **Test Frameworks:** xUnit, Moq, FluentAssertions
- **Code Coverage:** Available with `-Coverage` flag
- **Manual Test Scripts:** 3 PowerShell scripts
- **Performance Benchmarks:** 8 sample files tested

## Test Structure

```
tests/
├── FoundryWhisperSample.Tests/          # Unit and integration tests
│   ├── Services/                         # Service layer tests
│   │   ├── SampleAudioServiceTests.cs
│   │   └── TranscriptionServiceTests.cs
│   ├── Integration/                      # API integration tests
│   │   ├── HealthEndpointTests.cs
│   │   ├── SampleEndpointTests.cs
│   │   └── TranscriptionEndpointTests.cs
│   └── FoundryWhisperSample.Tests.csproj
├── run-tests.ps1                         # Automated test runner
├── manual-api-tests.ps1                  # Manual API testing script
├── performance-tests.ps1                 # Performance benchmarking
├── generate-test-data.ps1                # Test data generator
└── README.md                             # This file
```

## Test Files Overview

### Unit & Integration Tests

**[FoundryWhisperSample.Tests.csproj](FoundryWhisperSample.Tests/FoundryWhisperSample.Tests.csproj)**
- Test project file with xUnit, Moq, FluentAssertions dependencies
- Targets .NET 10 on Windows

**Service Layer Tests:**

- **[SampleAudioServiceTests.cs](FoundryWhisperSample.Tests/Services/SampleAudioServiceTests.cs)** - 6 unit tests
  - Sample file generation
  - Idempotency verification
  - Sample path resolution
  - File existence checking

- **[TranscriptionServiceTests.cs](FoundryWhisperSample.Tests/Services/TranscriptionServiceTests.cs)** - 4 unit tests
  - Input validation (null, empty paths)
  - File existence verification
  - Model alias parameter handling

**Integration Tests:**

- **[HealthEndpointTests.cs](FoundryWhisperSample.Tests/Integration/HealthEndpointTests.cs)** - 3 integration tests
  - `/health` endpoint availability
  - `/api/health/status` JSON response
  - Content-Type validation

- **[SampleEndpointTests.cs](FoundryWhisperSample.Tests/Integration/SampleEndpointTests.cs)** - 6 integration tests
  - Sample listing endpoint
  - Individual sample retrieval
  - Path traversal security protection
  - Invalid sample handling

- **[TranscriptionEndpointTests.cs](FoundryWhisperSample.Tests/Integration/TranscriptionEndpointTests.cs)** - 4 integration tests
  - Multipart form data handling
  - Format parameter validation
  - Empty file rejection
  - Response format verification

### PowerShell Test Scripts

**[run-tests.ps1](run-tests.ps1)** - Automated test runner
- Builds test project
- Runs all unit and integration tests
- Optional code coverage with ReportGenerator
- Supports filtering specific tests
- Verbose output mode

**[manual-api-tests.ps1](manual-api-tests.ps1)** - Manual API testing
- Tests live API endpoints
- Health check validation
- Sample endpoint verification
- Transcription with text and JSON formats
- Provides detailed pass/fail summary

**[performance-tests.ps1](performance-tests.ps1)** - Performance benchmarking
- Measures processing time for each sample file
- Multiple iterations for statistical accuracy
- Reports min/max/average times
- Calculates throughput (MB/s)
- Identifies fastest and slowest files

**[generate-test-data.ps1](generate-test-data.ps1)** - Test data generator
- Creates edge case audio files using Windows TTS
- Generates 7 test scenarios:
  - Very short audio (5 seconds)
  - Normal length (30 seconds)
  - Punctuation handling
  - Number transcription
  - Medical terminology
  - Silent pauses
  - Rapid speech
- Useful for regression testing

## Running Tests

### Automated Unit & Integration Tests

Run all tests using the test runner script:

```powershell
# Run all tests
.\tests\run-tests.ps1

# Run tests with code coverage
.\tests\run-tests.ps1 -Coverage

# Run tests with verbose output
.\tests\run-tests.ps1 -Verbose

# Run specific tests
.\tests\run-tests.ps1 -Filter "FullyQualifiedName~HealthEndpointTests"
```

Or use .NET CLI directly:

```powershell
# From repository root
dotnet test tests/FoundryWhisperSample.Tests/FoundryWhisperSample.Tests.csproj

# With code coverage
dotnet test tests/FoundryWhisperSample.Tests/FoundryWhisperSample.Tests.csproj --collect:"XPlat Code Coverage"
```

### Manual API Tests

Test the running application's API endpoints:

```powershell
# Start the application first
dotnet run --project src/FoundryWhisperSample/FoundryWhisperSample.csproj

# In another terminal, run manual tests
.\tests\manual-api-tests.ps1

# Test against different URL
.\tests\manual-api-tests.ps1 -BaseUrl "http://localhost:8080"
```

These tests verify:
- Health check endpoints
- Sample audio listing and retrieval
- Transcription endpoint with both text and JSON formats

### Performance Tests

Benchmark transcription performance across all sample files:

```powershell
# Start the application first
dotnet run --project src/FoundryWhisperSample/FoundryWhisperSample.csproj

# In another terminal, run performance tests
.\tests\performance-tests.ps1

# Run with more iterations for better averaging
.\tests\performance-tests.ps1 -Iterations 5

# Test against different URL
.\tests\performance-tests.ps1 -BaseUrl "http://localhost:8080"
```

Performance tests measure:
- Processing time for each audio file
- Average, minimum, and maximum times
- Throughput (MB/s)
- Comparison across different file sizes

### Generating Test Data

Create additional test audio files for edge cases:

```powershell
# Generate test data in default location (.\test_data)
.\tests\generate-test-data.ps1

# Generate test data in custom location
.\tests\generate-test-data.ps1 -OutputPath "C:\custom\path"
```

This creates 7 audio files using Windows Text-to-Speech:
- `very_short_5sec.wav` - Minimum length test
- `normal_length_30sec.wav` - Typical consultation
- `punctuation_test.wav` - Punctuation handling
- `numbers_test.wav` - Numeric transcription
- `medical_terms.wav` - Medical terminology
- `silent_pauses.wav` - Audio with pauses
- `rapid_speech.wav` - Fast speech rate

Use these files to test:
- Edge cases and boundary conditions
- Various audio characteristics
- Regression testing
- Quality assurance validation

## Test Categories

### Unit Tests

**SampleAudioServiceTests**
- Sample file generation
- File existence checking
- Sample path resolution
- Idempotency of sample creation

**TranscriptionServiceTests**
- Input validation
- Error handling
- Parameter acceptance
- File existence verification

### Integration Tests

**HealthEndpointTests**
- `/health` endpoint availability
- `/api/health/status` JSON response
- Response format validation

**SampleEndpointTests**
- Sample listing endpoint
- Individual sample retrieval
- Path traversal protection
- Error handling for invalid samples

**TranscriptionEndpointTests**
- Multipart form data handling
- Format parameter validation
- Empty file rejection
- Response format verification

## Test Requirements

### Prerequisites

- **.NET 10 SDK** - Required to build and run tests
- **xUnit** - Testing framework
- **Moq** - Mocking library
- **FluentAssertions** - Assertion library
- **Microsoft.AspNetCore.Mvc.Testing** - Integration test support

### For Manual Tests

- **PowerShell 5.1+** or **PowerShell Core 7+**
- **curl** - For HTTP requests (included in Windows 10+)
- **Running application** - Tests hit live endpoints

## CI/CD Integration

### GitHub Actions Example

```yaml
name: Tests

on: [push, pull_request]

jobs:
  test:
    runs-on: windows-latest
    steps:
      - uses: actions/checkout@v3
      
      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '10.0.x'
      
      - name: Restore dependencies
        run: dotnet restore
      
      - name: Build
        run: dotnet build --no-restore
      
      - name: Run tests
        run: dotnet test --no-build --verbosity normal --collect:"XPlat Code Coverage"
      
      - name: Upload coverage
        uses: codecov/codecov-action@v3
        with:
          files: ./tests/FoundryWhisperSample.Tests/TestResults/*/coverage.cobertura.xml
```

### Azure DevOps Example

```yaml
trigger:
  - main

pool:
  vmImage: 'windows-latest'

steps:
- task: UseDotNet@2
  inputs:
    version: '10.0.x'
    
- task: DotNetCoreCLI@2
  displayName: 'Restore packages'
  inputs:
    command: 'restore'
    
- task: DotNetCoreCLI@2
  displayName: 'Build solution'
  inputs:
    command: 'build'
    arguments: '--no-restore'
    
- task: DotNetCoreCLI@2
  displayName: 'Run tests'
  inputs:
    command: 'test'
    arguments: '--no-build --collect:"XPlat Code Coverage"'
    
- task: PublishCodeCoverageResults@1
  inputs:
    codeCoverageTool: 'Cobertura'
    summaryFileLocation: '$(Agent.TempDirectory)/**/coverage.cobertura.xml'
```

## Code Coverage

Generate and view code coverage reports:

```powershell
# Run tests with coverage
.\tests\run-tests.ps1 -Coverage

# Coverage report will be generated at:
# tests/FoundryWhisperSample.Tests/TestResults/CoverageReport/index.html

# Open in browser
start tests/FoundryWhisperSample.Tests/TestResults/CoverageReport/index.html
```

## Known Limitations

1. **Integration Tests**: Some tests require Foundry Local to be running and the Whisper model to be loaded. These may be skipped in CI/CD environments.

2. **Performance Tests**: Results vary based on:
   - CPU performance
   - Available memory
   - System load
   - First run vs subsequent runs (model caching)

3. **Mock Limitations**: The `FoundryModelService` is difficult to fully mock due to its dependency on the Foundry Local SDK. Some tests focus on input validation rather than full functionality.

## Troubleshooting

### Tests failing with "connection refused"

Ensure the application is running on the expected port:
```powershell
dotnet run --project src/FoundryWhisperSample/FoundryWhisperSample.csproj
```

### Build errors in test project

Restore NuGet packages:
```powershell
dotnet restore tests/FoundryWhisperSample.Tests/FoundryWhisperSample.Tests.csproj
```

### "Model not found" errors

Ensure Foundry Local is running and the Whisper model is downloaded:
```powershell
foundry service start
foundry model add openai-whisper-medium-generic-cpu:1
```

## Contributing

When adding new features:

1. **Add unit tests** for service logic
2. **Add integration tests** for API endpoints
3. **Update manual tests** if adding new endpoints
4. **Update performance tests** if changing transcription logic
5. **Ensure all tests pass** before submitting PR

## License

Tests are part of the Foundry Whisper Sample project and follow the same MIT license.
