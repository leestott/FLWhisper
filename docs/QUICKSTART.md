# Quick Start Guide

## Prerequisites

- **Windows 10/11** (ARM64 or x64)
- **.NET 10 SDK** — [Download here](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Foundry Local** installed and running
  ```powershell
  foundry --version
  ```

## Installation Steps

### 1. Install Foundry Local and Model

```powershell
# Start Foundry Local service
foundry service start

# Download and cache Whisper model
foundry model add openai-whisper-medium-generic-cpu:1
```

### 2. Clone and Build

```powershell
git clone https://github.com/leestott/FLWhisperDemo.git
cd FLWhisperDemo
dotnet restore
```

### 3. Run the Application

```powershell
dotnet run --project src/FoundryWhisperSample/FoundryWhisperSample.csproj
```

The application will start on **http://localhost:5192**

## Quick Test

### Test the Health Endpoint

```powershell
Invoke-RestMethod -Uri http://localhost:5192/health
```

### Test Transcription

```powershell
# Use a sample audio file
$audioFile = Get-Item "sample_audio/SarahDemo/patient_checkin_short.wav"
Invoke-RestMethod -Uri http://localhost:5192/v1/audio/transcriptions `
  -Method Post `
  -Form @{ file = $audioFile } | ConvertTo-Json
```

## Using the Web Interface

1. Open your browser to **http://localhost:5192**
2. Select a sample from the dropdown or upload your own audio file
3. Preview the audio by clicking the play button
4. Click **Transcribe** to process the audio
5. View the transcription results with timestamps

## Troubleshooting

### Port Already in Use
If port 5192 is in use, modify `Properties/launchSettings.json`:
```json
{
  "applicationUrl": "http://localhost:YOURPORT"
}
```

### Model Not Found
Ensure the Whisper model is downloaded:
```powershell
foundry model list
foundry model add openai-whisper-medium-generic-cpu:1
```

### Foundry Service Not Running
```powershell
foundry service start
foundry service status
```

## Next Steps

- Read the [API Documentation](API.md) for detailed endpoint information
- Review [Architecture](ARCHITECTURE.md) to understand the system design
- Check out the [Showcase Scenario](SHOWCASE_SCENARIO.md) for real-world use cases

