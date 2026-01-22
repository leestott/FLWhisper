# Architecture

## Overview

FoundryWhisperSample demonstrates a **privacy-first, locally-hosted speech-to-text transcription service** built with ASP.NET Core 10 and Microsoft Foundry Local.  All processing happens locally in-process with no cloud dependencies.

---

## High-Level Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                     Client Layer (Browser/API)               │
└─────────────────────────────────────────────────────────────┘
                            ↓  HTTP
┌──────────────────────────────────────────────────────────────┐
│               ASP.NET Core 10 Minimal API                     │
│  • Program.cs - Endpoints & Middleware                       │
│  • Static Files (wwwroot/)                                   │
│  • Health Checks                                             │
│  • Swagger/OpenAPI                                           │
└──────────────────────────────────────────────────────────────┘
                            ↓
┌──────────────────────────────────────────────────────────────┐
│                     Service Layer                             │
│  ┌────────────────────────┬───────────────────────────────┐ │
│  │ FoundryModelService    │ TranscriptionService          │ │
│  │ • Model init/loading   │ • Audio processing            │ │
│  │ • Execution providers  │ • TranscribeAudioAsync        │ │
│  └────────────────────────┴───────────────────────────────┘ │
│  ┌───────────────────────────────────────────────────────┐  │
│  │ SampleAudioService  • Demo file generation/serving     │  │
│  └───────────────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────────────────┘
                            ↓
┌──────────────────────────────────────────────────────────────┐
│          Microsoft.AI.Foundry.Local.WinML v0.8.2.1           │
│              In-Process Model Execution                       │
└──────────────────────────────────────────────────────────────┘
                            ↓
┌──────────────────────────────────────────────────────────────┐
│          OpenAI Whisper Medium CPU Model                      │
│        openai-whisper-medium-generic-cpu:1                    │
└──────────────────────────────────────────────────────────────┘
```

---

## Key Components

### 1. Program.cs - Application Entry Point

**API Endpoints:**

| Endpoint | Method | Purpose |
|----------|--------|---------|
| `/` | GET | Serve web UI |
| `/health` | GET | Detailed health check |
| `/api/health/status` | GET | Fast status check |
| `/api/samples` | GET | List demo audio files |
| `/api/samples/{file}` | GET | Stream audio file |
| `/v1/audio/transcriptions` | POST | Transcribe audio |
| `/swagger` | GET | API documentation |

**Middleware Pipeline:**
```csharp
app.UseStaticFiles();              // Serve wwwroot files
app.UseErrorHandling();            // Global error handler
app.MapHealthChecks("/health");    // Health check
app.UseSwagger();                  // OpenAPI
app.UseSwaggerUI();                // Swagger UI
```

### 2. FoundryModelService

**Location:** [Services/FoundryModelService.cs](../src/FoundryWhisperSample/Services/FoundryModelService.cs)

**Responsibilities:**
- Initialize Foundry Local `ModelManager`
- Ensure WinML execution provider
- Add/load Whisper model
- Select CPU-optimized variant

**Key Code:**
```csharp
public async Task<ModelManager> InitializeAsync()
{
    var manager = new ModelManager(
        modelAlias,
        usageMode: ModelUsageMode.InProcessModel
    );
    
    await manager.EnsureExecutionProviders(...);
    await manager.Models.AddAsync(modelAlias, modelId);
    await manager.Models.LoadAsync(modelId);
    
    return manager;
}
```

**Configuration:**
- Model: `openai-whisper-medium-generic-cpu:1`
- Execution Provider: WinML (CPU-optimized)
- Usage Mode: InProcessModel

### 3. TranscriptionService

**Location:** [Services/TranscriptionService.cs](../src/FoundryWhisperSample/Services/TranscriptionService.cs)

**Responsibilities:**
- Accept audio uploads
- Get audio client from ModelManager
- Call `TranscribeAudioAsync`
- Return transcription results

**Key Code:**
```csharp
public async Task<TranscriptionResult> TranscribeAsync(
    ModelManager manager, 
    string audioFilePath, 
    string modelAlias)
{
    var audioClient = manager.GetAudioClient(modelAlias);
    using var fileStream = File.OpenRead(audioFilePath);
    return await audioClient.TranscribeAudioAsync(fileStream, audioFilePath);
}
```

**Supported Formats:** WAV, MP3, M4A, FLAC, OGG

### 4. SampleAudioService

**Location:** [Services/SampleAudioService.cs](../src/FoundryWhisperSample/Services/SampleAudioService.cs)

**Responsibilities:**
- Generate 8 medical demo scenarios using System.Speech
- Store samples in `sample_audio/SarahDemo/`
- List available samples with metadata
- Stream sample files

**Demo Files:**
1. `patient_checkin_short.wav` - 10s check-in
2. `initial_consultation.wav` - 30s consultation
3. `followup_visit.wav` - 45s follow-up
4. `medical_history_comprehensive.wav` - 90s history
5. `treatment_plan_discussion.wav` - 60s treatment plan
6. `research_consent_interview.wav` - 90s consent
7. `symptom_assessment_detailed.wav` - 50s assessment
8. `post_treatment_evaluation.wav` - 45s evaluation

### 5. Web UI

**Location:** [wwwroot/](../src/FoundryWhisperSample/wwwroot/)

**Files:**
- `index.html` - Medical-themed interface with dropdown selector
- `app.js` - Client-side logic, API calls, result rendering
- `styles.css` - Medical blue/purple theme, gradients, responsive

**Features:**
- Drag & drop file upload
- Dropdown selector for demo samples
- Audio preview player
- Transcription with progress
- Segment viewer with timestamps
- Copy to clipboard

---

## Data Flow

### Transcription Flow

```
1. User uploads audio (Web UI or API)
   ↓
2. POST /v1/audio/transcriptions (multipart/form-data)
   ↓
3. Save to temporary file
   ↓
4. TranscriptionService.TranscribeAsync()
   ↓
5. Get AudioClient from ModelManager
   ↓
6. TranscribeAudioAsync() → Foundry Local (in-process)
   ↓
7. Whisper model inference (CPU)
   ↓
8. Return JSON with text + segments
   ↓
9. Delete temp file
   ↓
10. Render results in UI
```

---

## Technology Stack

### Backend

| Technology | Version | Purpose |
|------------|---------|---------|
| .NET | 10.0 | Runtime |
| ASP.NET Core | 10.0 | Web framework |
| Microsoft.AI.Foundry.Local.WinML | 0.8.2.1 | AI SDK |
| Swashbuckle.AspNetCore | Latest | OpenAPI/Swagger |
| System.Speech | Built-in | Demo TTS |

### Frontend

| Technology | Purpose |
|------------|---------|
| HTML5 | Structure |
| CSS3 | Styling/animations |
| JavaScript ES6+ | Client logic |
| Fetch API | HTTP requests |

### Infrastructure

- **AI Runtime**: Foundry Local (in-process)
- **Model**: OpenAI Whisper Medium CPU
- **Execution**: WinML (DirectML)
- **Platform**: Windows 10/11 (ARM64/x64)

---

## Design Decisions

### 1. Minimal APIs

**Why:** Simpler than MVC controllers, less boilerplate, better performance

```csharp
app.MapPost("/v1/audio/transcriptions", async (IFormFile file) => 
{
    // Handle transcription inline
}).DisableAntiforgery();
```

### 2. In-Process Foundry

**Why:** No HTTP overhead, simpler deployment, better privacy

```csharp
usageMode: ModelUsageMode.InProcessModel  // Everything in memory
```

### 3. Dropdown Selector

**Why:** Cleaner UI than scrollable list for 8 samples

```javascript
const option = document.createElement('option');
option.value = sample.name;
sampleSelect.appendChild(option);
```

### 4. Disable Anti-Forgery

**Why:** Local-only app, simplifies API usage

**Note:** Re-enable for public deployment!

---

## Performance

**Hardware:** Snapdragon X Elite (ARM64)  
**Model:** Whisper Medium CPU

| Audio Length | Processing Time |
|--------------|-----------------|
| 10 seconds | ~20 seconds |
| 30 seconds | ~45 seconds |
| 60 seconds | ~90 seconds |

**Optimizations:**
- CPU model variant selection
- WinML execution provider
- Fast health checks (no model init)
- HTTP range support for streaming

---

## Security & Privacy

### Privacy Features

✅ 100% local processing  
✅ No external API calls  
✅ Temporary file cleanup  
✅ No telemetry

### Security Considerations

- File type/size validation
- Generic error messages
- CORS disabled (enable for production)

**Production CORS:**
```csharp
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy => {
        policy.WithOrigins("https://yourdomain.com")
              .AllowAnyMethod();
    });
});
```

---

## Configuration

### appsettings.json

```json
{
  "Foundry": {
    "ModelAlias": "whisper-medium"
  }
}
```

### Environment Variable

```powershell
$env:Foundry__ModelAlias = "whisper-large"
```

---

## Deployment

### Development

```powershell
cd src/FoundryWhisperSample
dotnet run
```

Application starts on **http://localhost:5192**

### Production

```powershell
dotnet publish -c Release -o ./publish
cd publish
.\FoundryWhisperSample.exe
```

---

## Future Enhancements

- Batch processing (multiple files)
- Real-time streaming (WebSocket)
- Speaker diarization
- Additional models (Whisper Large)
- SRT/VTT subtitle export
- Docker support

---

## Conclusion

FoundryWhisperSample demonstrates:

✅ **Simplicity**: Minimal APIs with clear architecture  
✅ **Privacy**: 100% local, in-process execution  
✅ **Performance**: CPU-optimized with WinML  
✅ **Usability**: Modern web UI with dropdown selector  

Perfect for learning, prototyping, and privacy-focused applications.

---

**More Information:**
- [Quick Start Guide](QUICKSTART.md)
- [API Reference](API.md)
- [Showcase Scenario](SHOWCASE_SCENARIO.md)
