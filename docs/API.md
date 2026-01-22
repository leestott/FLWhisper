# API Reference

Base URL: `http://localhost:5192`

## Health Endpoints

### Check System Health

**GET** `/health`

Returns detailed health status including model availability.

**Response:**
```json
{
  "status": "Healthy",
  "model": "openai-whisper-medium-generic-cpu:1"
}
```

### Quick Status Check

**GET** `/api/health/status`

Fast health check without full model initialization.

**Response:**
```json
{
  "status": "Healthy",
  "model": "whisper-medium",
  "foundryInitialized": true
}
```

## Sample Audio Endpoints

### List Available Samples

**GET** `/api/samples`

Returns array of demo audio files with metadata.

**Response:**
```json
[
  {
    "name": "patient_checkin_short.wav",
    "size": 882040
  },
  {
    "name": "initial_consultation.wav",
    "size": 1935361
  }
]
```

### Stream Sample Audio

**GET** `/api/samples/{filename}`

Streams a specific demo audio file. Supports HTTP range requests for seeking.

**Parameters:**
- `filename` (path) — Name of the audio file

**Response:** Audio stream with `Content-Type: audio/wav`

**Example:**
```powershell
Invoke-WebRequest -Uri "http://localhost:5192/api/samples/patient_checkin_short.wav" -OutFile "audio.wav"
```

## Transcription Endpoint

### Transcribe Audio File

**POST** `/v1/audio/transcriptions`

Transcribes audio using the Whisper model. Compatible with OpenAI's transcription API format.

**Content-Type:** `multipart/form-data`

**Form Fields:**
- `file` (required) — Audio file to transcribe (WAV, MP3, M4A, etc.)
- `model` (optional) — Model alias (default: `whisper-medium`)

**Response (200 OK):**
```json
{
  "text": "Doctor: Good morning, how are you feeling today? Patient: Much better, thank you.",
  "segments": [
    {
      "id": 0,
      "start": 0.0,
      "end": 2.8,
      "text": "Doctor: Good morning, how are you feeling today?",
      "tokens": [50364, 9653, 25, 2205, 2446, 11, 577, 366, 291, 2633, 965, 30],
      "temperature": 0.0,
      "avg_logprob": -0.25,
      "compression_ratio": 1.45,
      "no_speech_prob": 0.01
    }
  ],
  "language": "en",
  "duration": 10.5
}
```

**Response (400 Bad Request):**
```json
{
  "error": "No audio file provided"
}
```

**Response (500 Internal Server Error):**
```json
{
  "error": "Transcription failed: [error details]"
}
```

**Example with PowerShell:**
```powershell
$audioFile = Get-Item "path/to/audio.wav"
$response = Invoke-RestMethod -Uri "http://localhost:5192/v1/audio/transcriptions" `
  -Method Post `
  -Form @{ file = $audioFile }

Write-Host $response.text
```

**Example with curl:**
```bash
curl -X POST http://localhost:5192/v1/audio/transcriptions \
  -F "file=@audio.wav" \
  -F "model=whisper-medium"
```

## Interactive Documentation

### Swagger UI

**GET** `/swagger`

Provides interactive API documentation with ability to test endpoints directly in the browser.

Navigate to `http://localhost:5192/swagger` to explore the API interactively.

## Response Formats

### Transcription Response Fields

| Field | Type | Description |
|-------|------|-------------|
| `text` | string | Full transcription text |
| `segments` | array | Array of transcribed segments with timestamps |
| `segments[].id` | integer | Segment identifier |
| `segments[].start` | number | Start time in seconds |
| `segments[].end` | number | End time in seconds |
| `segments[].text` | string | Transcribed text for this segment |
| `segments[].tokens` | array | Token IDs from the model |
| `segments[].temperature` | number | Sampling temperature used |
| `segments[].avg_logprob` | number | Average log probability |
| `segments[].compression_ratio` | number | Text compression ratio |
| `segments[].no_speech_prob` | number | Probability of no speech |
| `language` | string | Detected language code (e.g., "en") |
| `duration` | number | Audio duration in seconds |

## Error Handling

All endpoints return consistent error responses:

```json
{
  "error": "Description of what went wrong"
}
```

HTTP status codes:
- `200` — Success
- `400` — Bad request (missing/invalid parameters)
- `404` — Resource not found
- `500` — Internal server error

## Rate Limiting

Currently no rate limiting is implemented as this is designed for local use. For production deployments, consider adding rate limiting middleware.

## CORS

CORS is not configured as the application is designed to run locally. If you need to access the API from a different origin, update `Program.cs` to add CORS support.

