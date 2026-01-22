# SarahCare Whisper — Local Medical Transcription

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)
[![Foundry Local](https://img.shields.io/badge/Foundry-Local-blue)](https://learn.microsoft.com/windows/ai/local-ai)

A privacy-first medical transcription application that runs entirely on your local machine. Built for Dr. Sarah Chen's medical research, this sample demonstrates HIPAA-friendly audio transcription using **Microsoft AI Foundry Local** and **OpenAI Whisper** models — no cloud required.

![SarahCare Main Interface](images/screenshots/01-main-interface.png)

## ✨ Features

- 🔒 **100% Local Processing** — All transcription happens on your device
- 🏥 **HIPAA Compliant** — No data ever leaves your machine
- ⚡ **Fast & Accurate** — Powered by Whisper medium model
- 🎯 **Medical Context** — Pre-loaded with 8 medical interview samples
- 🌐 **Modern Web UI** — Clean, responsive interface
- 🔌 **REST API** — OpenAI-compatible transcription endpoint

### Application Screenshots

<details>
<summary>📸 Click to view more screenshots</summary>

#### Sample Selection
![Sample Audio Selection](images/screenshots/02-sample-selection.png)

#### Audio Preview
![Audio Preview Player](images/screenshots/03-audio-preview.png)

#### Format Options
![Export Format Selection](images/screenshots/04-format-options.png)

#### Transcription in Progress
![Transcribing Audio](images/screenshots/05-transcribing.png)

#### Text Result
![Text Format Result](images/screenshots/06-transcription-text-result.png)

#### JSON Result
![JSON Format Result](images/screenshots/07-transcription-json-result.png)

</details>

> **⚠️ SDK Limitation:** The current SDK version (v0.8.2.1) only supports text output without timestamps.
>
> ![SDK Limitation Notice](images/screenshots/08-sdk-limitation-notice.png)

## 📋 Prerequisites

- **Windows 10/11** (ARM64 or x64)
- **.NET 10 SDK** — [Download here](https://dotnet.microsoft.com/download/dotnet/10.0)
- **Foundry Local** — Installed and running
  ```powershell
  foundry --version
  ```

## 🚀 Quick Start

### 1. Clone the Repository
```powershell
git clone https://github.com/yourusername/FLWhisper.git
cd FLWhisperDemo
```

### 2. Start Foundry Local & Download Model
```powershell
foundry service start
foundry model add openai-whisper-medium-generic-cpu:1
```

### 3. Build and Run
```powershell
dotnet restore
dotnet run --project src/FoundryWhisperSample/FoundryWhisperSample.csproj
```

### 4. Open Your Browser
Navigate to **http://localhost:5192**

![Application Screenshot](images/screenshots/01-main-interface.png))

## 🎯 Usage

### Web Interface

1. **Select a Sample** — Choose from 8 pre-recorded medical interviews
2. **Or Upload Your Own** — Drag & drop an audio file (WAV, MP3, M4A)
3. **Preview** — Listen to the audio before transcribing
4. **Transcribe** — Click the button and wait for results
5. **View Results** — See full transcription with timestamps

![Transcription Result](images/screenshots/06-transcription-text-result.png)

### API Usage

```powershell
# Health Check
Invoke-RestMethod -Uri http://localhost:5192/health

# List Samples
Invoke-RestMethod -Uri http://localhost:5192/api/samples

# Transcribe Audio
$audioFile = Get-Item "path/to/audio.wav"
Invoke-RestMethod -Uri http://localhost:5192/v1/audio/transcriptions `
  -Method Post `
  -Form @{ file = $audioFile }
```

## 📦 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/health` | Health check (model availability) |
| `GET` | `/api/health/status` | Quick service status check |
| `GET` | `/api/samples` | List available demo audio files |
| `GET` | `/api/samples/{file}` | Stream a specific sample audio file |
| `POST` | `/v1/audio/transcriptions` | Transcribe audio (OpenAI compatible) |
| `GET` | `/swagger` | Interactive API documentation |

### Transcription Request

**POST** `/v1/audio/transcriptions`

**Content-Type:** `multipart/form-data`

**Parameters:**
- `file` (required) — Audio file to transcribe
- `model` (optional) — Model alias (default: `whisper-medium`)
- `format` (optional) — Output format: `text` (default) or `json`

**Response (text format):**
```
Doctor: Good morning, how are you feeling today? Patient: Much better, thank you.
```

**Response (json format):**
```json
{
  "text": "Doctor: Good morning, how are you feeling today? Patient: Much better, thank you.",
  "language": "en",
  "duration": 10.5
}
```

> **⚠️ SDK Limitation:** Microsoft.AI.Foundry.Local SDK v0.8.2.1 does not currently support segment-level timestamps or word-level timing information. Only the complete transcribed text is available. Future SDK versions may add these features.

## 🏗️ Architecture

```
┌─────────────┐     HTTP      ┌──────────────┐     In-Process    ┌─────────────┐
│  Web Browser│ ──────────────▶│  ASP.NET API │ ─────────────────▶│  Foundry    │
│   (Client)  │                │  (Minimal)   │                    │   Local     │
└─────────────┘                └──────────────┘                    └─────────────┘
                                       │                                   │
                                       ▼                                   ▼
                               ┌──────────────┐                    ┌─────────────┐
                               │  Static Files│                    │   Whisper   │
                               │   (wwwroot)  │                    │    Model    │
                               └──────────────┘                    └─────────────┘
```

### Technology Stack

- **Frontend:** Vanilla JavaScript, HTML5, CSS3
- **Backend:** ASP.NET Core 10 Minimal API
- **AI SDK:** Microsoft.AI.Foundry.Local.WinML
- **Model:** OpenAI Whisper Medium (CPU optimized)
- **Audio:** Native HTML5 Audio API

## 📁 Project Structure

```
FLWhisperDemo/
├── src/FoundryWhisperSample/
│   ├── Program.cs                    # Application entry point & API routes
│   ├── Health/
│   │   └── FoundryHealthCheck.cs     # Health check implementation
│   ├── Middleware/
│   │   └── ErrorHandlingMiddleware.cs # Global error handler
│   ├── Options/
│   │   └── FoundryOptions.cs         # Configuration options
│   ├── Services/
│   │   ├── FoundryModelService.cs    # Model loading & management
│   │   ├── TranscriptionService.cs   # Audio transcription logic
│   │   └── SampleAudioService.cs     # Sample audio file management
│   ├── wwwroot/
│   │   ├── index.html                # Main UI
│   │   ├── app.js                    # Client-side logic
│   │   └── styles.css                # Styling
│   ├── appsettings.json              # Application configuration
│   └── FoundryWhisperSample.csproj   # Project file
├── sample_audio/SarahDemo/           # Pre-recorded demo files (8 samples)
├── docs/                             # Additional documentation
├── images/                           # Screenshots for README
├── FoundryWhisperSample.sln          # Visual Studio solution
├── start.ps1                         # Quick start script
└── README.md                         # This file
```

## 🎥 Demo Scenarios

The application includes 8 pre-recorded medical interview samples:

1. **patient_checkin_short.wav** (861 KB) — Quick 10s patient check-in
2. **initial_consultation.wav** (1.9 MB) — 30s initial consultation
3. **followup_visit.wav** (2.9 MB) — 45s follow-up visit
4. **medical_history_comprehensive.wav** (4.7 MB) — 90s medical history
5. **treatment_plan_discussion.wav** (3.6 MB) — 60s treatment plan
6. **research_consent_interview.wav** (5.2 MB) — 90s research consent
7. **symptom_assessment_detailed.wav** (4.0 MB) — 50s symptom assessment
8. **post_treatment_evaluation.wav** (3.6 MB) — 45s post-treatment evaluation

## 🔧 Configuration

Edit `appsettings.json` to customize settings:

```json
{
  "Foundry": {
    "ModelAlias": "whisper-medium",
    "LogLevel": "Debug"
  }
}
```

**Environment Variables:**
- `Foundry__ModelAlias` — Override default model

## 🧪 Testing

### Automated Tests

The project includes comprehensive unit and integration tests:

```powershell
# Run all tests
.\tests\run-tests.ps1

# Run tests with code coverage
.\tests\run-tests.ps1 -Coverage

# Or use .NET CLI
dotnet test tests/FoundryWhisperSample.Tests/FoundryWhisperSample.Tests.csproj
```

### Manual API Tests

```powershell
# Start the application first
dotnet run --project src/FoundryWhisperSample/FoundryWhisperSample.csproj

# In another terminal, run manual tests
.\tests\manual-api-tests.ps1
```

### Performance Tests

```powershell
# Benchmark transcription performance
.\tests\performance-tests.ps1
```

See [tests/README.md](tests/README.md) for detailed testing documentation.

## 📚 Documentation

- [Quick Start Guide](docs/QUICKSTART.md)
- [API Documentation](docs/API.md)
- [Architecture Details](docs/ARCHITECTURE.md)
- [Showcase Scenario](docs/SHOWCASE_SCENARIO.md)

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- **Microsoft AI Foundry Team** — For the local AI runtime
- **OpenAI** — For the Whisper model
- **Dr. Sarah Chen** (Fictional) — For inspiring the medical use case

## 📞 Support

For issues and questions:
- Open an [Issue](https://github.com/yourusername/FLWhisperDemo/issues)
- Check the [docs folder](docs/)
- Review [Foundry Local documentation](https://learn.microsoft.com/windows/ai/local-ai)

---

Made with ❤️ for privacy-conscious developers
