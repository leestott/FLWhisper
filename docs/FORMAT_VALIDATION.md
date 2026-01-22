# Output Format Validation Guide

This document provides examples and validation criteria for each supported transcription output format.

---

## Supported Output Formats

### 1. **JSON - Rich Metadata**

**Purpose:** Machine-readable format with complete metadata  
**Use Cases:** API integration, training data, detailed analysis  
**Content-Type:** `application/json`

**Example Output:**
```json
{
  "text": "Doctor: Good morning, how are you feeling today? Patient: Much better, thank you.",
  "segments": [
    {
      "id": 0,
      "start": 0.0,
      "end": 2.8,
      "text": "Doctor: Good morning, how are you feeling today?",
      "tokens": [50364, 9653, 25, 2205, 2446],
      "temperature": 0.0,
      "avg_logprob": -0.25,
      "compression_ratio": 1.45,
      "no_speech_prob": 0.01,
      "confidence": 0.96
    },
    {
      "id": 1,
      "start": 2.8,
      "end": 6.2,
      "text": "Patient: Much better, thank you.",
      "confidence": 0.95
    }
  ],
  "language": "en",
  "duration": 10.5
}
```

**Validation Criteria:**
- ✅ Valid JSON structure
- ✅ Contains `text` field with full transcription
- ✅ Contains `segments` array with timestamp data
- ✅ Each segment has `start`, `end`, `text`, `confidence`
- ✅ Includes `language` and `duration` metadata

---

### 2. **Plain Text - Simple Readable**

**Purpose:** Clean text without formatting  
**Use Cases:** Reading, summarization, NLP tasks  
**Content-Type:** `text/plain`

**Example Output:**
```
Doctor: Good morning, how are you feeling today? Patient: Much better, thank you. The pain has decreased significantly. Doctor: That's excellent news. Any side effects from the medication? Patient: None at all.
```

**Validation Criteria:**
- ✅ Single continuous text block
- ✅ No timestamps
- ✅ No metadata
- ✅ Readable and properly formatted
- ✅ Preserves speaker labels if present

---

### 3. **Timestamped Text - Segmented with Time Markers**

**Purpose:** Text with human-readable timestamps  
**Use Cases:** Editing, review, time-aligned reading  
**Content-Type:** `text/plain`

**Example Output:**
```
[0:00.000 → 0:02.800] Doctor: Good morning, how are you feeling today?
[0:02.800 → 0:06.200] Patient: Much better, thank you. The pain has decreased significantly.
[0:06.200 → 0:08.500] Doctor: That's excellent news. Any side effects from the medication?
[0:08.500 → 0:09.800] Patient: None at all.
```

**Validation Criteria:**
- ✅ Each segment on separate line
- ✅ Timestamps in format `[M:SS.mmm → M:SS.mmm]`
- ✅ Text follows timestamp on same line
- ✅ Chronologically ordered
- ✅ No gaps in timing (end of one = start of next)

---

### 4. **SRT - SubRip Subtitles**

**Purpose:** Most widely supported subtitle format  
**Use Cases:** Video editing, YouTube, media players  
**Content-Type:** `text/plain`

**Example Output:**
```
1
00:00:00,000 --> 00:00:02,800
Doctor: Good morning, how are you feeling today?

2
00:00:02,800 --> 00:00:06,200
Patient: Much better, thank you. The pain has decreased significantly.

3
00:00:06,200 --> 00:00:08,500
Doctor: That's excellent news. Any side effects from the medication?

4
00:00:08,500 --> 00:00:09,800
Patient: None at all.
```

**Validation Criteria:**
- ✅ Sequential numbering starting from 1
- ✅ Timestamps in format `HH:MM:SS,mmm --> HH:MM:SS,mmm`
- ✅ Text block after timestamp
- ✅ Blank line between entries
- ✅ Comma separator for milliseconds (not period)

---

### 5. **VTT - WebVTT Subtitles**

**Purpose:** Modern web standard for captions  
**Use Cases:** HTML5 video, web players, accessibility  
**Content-Type:** `text/vtt`

**Example Output:**
```
WEBVTT

1
00:00:00.000 --> 00:00:02.800
Doctor: Good morning, how are you feeling today?

2
00:00:02.800 --> 00:00:06.200
Patient: Much better, thank you. The pain has decreased significantly.

3
00:00:06.200 --> 00:00:08.500
Doctor: That's excellent news. Any side effects from the medication?

4
00:00:08.500 --> 00:00:09.800
Patient: None at all.
```

**Validation Criteria:**
- ✅ Starts with `WEBVTT` header
- ✅ Blank line after header
- ✅ Sequential numbering (optional but included)
- ✅ Timestamps in format `HH:MM:SS.mmm --> HH:MM:SS.mmm`
- ✅ Period separator for milliseconds (not comma)
- ✅ Blank line between entries

---

### 6. **CSV - Tabular Data**

**Purpose:** Spreadsheet-compatible segment data  
**Use Cases:** Data analysis, Excel, reporting  
**Content-Type:** `text/csv`

**Example Output:**
```
Start,End,Duration,Text,Confidence
0.000,2.800,2.800,"Doctor: Good morning, how are you feeling today?",0.9600
2.800,6.200,3.400,"Patient: Much better, thank you. The pain has decreased significantly.",0.9500
6.200,8.500,2.300,"Doctor: That's excellent news. Any side effects from the medication?",0.9700
8.500,9.800,1.300,"Patient: None at all.",0.9400
```

**Validation Criteria:**
- ✅ Header row: `Start,End,Duration,Text,Confidence`
- ✅ Numeric values with 3 decimal places for time
- ✅ Confidence score with 4 decimal places
- ✅ Text properly escaped (quotes doubled, wrapped if contains comma)
- ✅ Duration calculated correctly (End - Start)
- ✅ Valid CSV syntax

---

## Format Comparison Matrix

| Format | Timestamps | Metadata | Machine-Readable | Human-Readable | File Size |
|--------|-----------|----------|------------------|----------------|-----------|
| **JSON** | ✅ Precise | ✅ Rich | ✅✅✅ | ⚠️ | Large |
| **Plain Text** | ❌ | ❌ | ✅✅ | ✅✅✅ | Smallest |
| **Timestamped** | ✅ Readable | ❌ | ✅ | ✅✅✅ | Small |
| **SRT** | ✅ Standard | ⚠️ Basic | ✅✅ | ✅✅ | Medium |
| **VTT** | ✅ Standard | ⚠️ Basic | ✅✅ | ✅✅ | Medium |
| **CSV** | ✅ Precise | ✅ Confidence | ✅✅✅ | ✅✅ | Medium |

---

## Testing Checklist

### Pre-Test Setup
- [ ] Application running on http://localhost:5192
- [ ] Sample audio files available
- [ ] All 6 formats visible in dropdown
- [ ] Format descriptions display correctly

### Test Each Format

#### JSON Format
- [ ] Select "JSON - Rich metadata"
- [ ] Click Transcribe
- [ ] Verify valid JSON structure
- [ ] Check segments array present
- [ ] Verify confidence scores included
- [ ] Copy button works
- [ ] Can paste into JSON validator

#### Plain Text Format
- [ ] Select "Plain Text - Simple readable text"
- [ ] Click Transcribe
- [ ] Verify no timestamps present
- [ ] Text is continuous and readable
- [ ] No JSON structure
- [ ] Copy button works

#### Timestamped Text Format
- [ ] Select "Timestamped Text - Text with time markers"
- [ ] Click Transcribe
- [ ] Verify format: `[M:SS.mmm → M:SS.mmm] text`
- [ ] Each segment on separate line
- [ ] Times are chronological
- [ ] Copy button works

#### SRT Format
- [ ] Select "SRT - SubRip subtitles"
- [ ] Click Transcribe
- [ ] Verify sequential numbering
- [ ] Check timestamp format: `HH:MM:SS,mmm`
- [ ] Blank lines between blocks
- [ ] Can import into video editor
- [ ] Copy button works

#### VTT Format
- [ ] Select "VTT - WebVTT subtitles"
- [ ] Click Transcribe
- [ ] Verify starts with `WEBVTT`
- [ ] Check timestamp format: `HH:MM:SS.mmm`
- [ ] Period (not comma) in timestamps
- [ ] Can load in HTML5 video player
- [ ] Copy button works

#### CSV Format
- [ ] Select "CSV - Tabular segment data"
- [ ] Click Transcribe
- [ ] Verify header row present
- [ ] Check comma-separated values
- [ ] Text with commas properly quoted
- [ ] Can import into Excel/Google Sheets
- [ ] Copy button works

### Cross-Format Validation
- [ ] Same audio produces consistent text across all formats
- [ ] Timestamps match between JSON/CSV/SRT/VTT
- [ ] Duration calculations correct
- [ ] No data loss between formats
- [ ] Special characters handled (quotes, commas, newlines)

### Error Handling
- [ ] Invalid audio file shows error
- [ ] Large file (>500MB) rejected gracefully
- [ ] Corrupt file handled with error message
- [ ] Network errors display correctly

---

## Common Issues & Solutions

### Issue: SRT won't import into video editor
**Solution:** Ensure comma separator in timestamps (not period)
```
✅ Correct: 00:00:01,500
❌ Wrong:   00:00:01.500
```

### Issue: CSV text appears in multiple columns
**Solution:** Verify text with commas is quoted
```
✅ Correct: "Hello, world"
❌ Wrong:   Hello, world
```

### Issue: VTT doesn't load in browser
**Solution:** Must start with WEBVTT header
```
✅ Correct: WEBVTT\n\n1\n...
❌ Wrong:   1\n00:00:00.000...
```

### Issue: Timestamped text hard to read
**Solution:** Use Plain Text for reading, Timestamped for editing

---

## Format Selection Guide

**Choose JSON if you need:**
- API integration
- Training data
- Complete metadata
- Programmatic access

**Choose Plain Text if you need:**
- Reading/summarization
- NLP processing
- Simplest format
- Smallest file size

**Choose Timestamped Text if you need:**
- Human-readable with times
- Editing reference
- Quick review
- Time-aware reading

**Choose SRT if you need:**
- Video subtitles
- YouTube upload
- Media player compatibility
- Industry standard

**Choose VTT if you need:**
- Web video captions
- HTML5 player
- Accessibility features
- Modern standard

**Choose CSV if you need:**
- Data analysis
- Spreadsheet import
- Reporting
- Statistical analysis

---

## Sample Test Commands

### Test with PowerShell

```powershell
# Test all formats
$formats = @('json', 'text', 'text-timestamped', 'srt', 'vtt', 'csv')
$audioFile = Get-Item "sample_audio/SarahDemo/patient_checkin_short.wav"

foreach ($format in $formats) {
    Write-Host "Testing format: $format"
    $form = @{
        file = $audioFile
        format = $format
    }
    
    $result = Invoke-RestMethod -Uri "http://localhost:5192/v1/audio/transcriptions" `
        -Method Post `
        -Form $form
    
    $outputFile = "test_output_$format.txt"
    if ($format -eq 'json') {
        $result | ConvertTo-Json -Depth 10 | Out-File $outputFile
    } else {
        $result | Out-File $outputFile
    }
    
    Write-Host "  ✓ Saved to $outputFile"
}

Write-Host "`n✅ All formats tested successfully!"
```

---

## Validation Results Template

```
Format Validation Results - [Date]

✅ JSON Format
   - Valid structure: YES
   - Segments present: YES
   - Metadata complete: YES
   
✅ Plain Text Format
   - No timestamps: YES
   - Readable: YES
   
✅ Timestamped Text Format
   - Correct format: YES
   - Chronological: YES
   
✅ SRT Format
   - Sequential numbering: YES
   - Correct timestamps: YES
   - Blank lines: YES
   
✅ VTT Format
   - WEBVTT header: YES
   - Period separator: YES
   
✅ CSV Format
   - Valid CSV: YES
   - Proper escaping: YES
   - Opens in Excel: YES

Overall: ALL FORMATS VALIDATED ✅
```

---

## Next Steps

1. Run through testing checklist
2. Verify each format with multiple audio samples
3. Test edge cases (long audio, multiple speakers, etc.)
4. Validate import into external tools (video editors, Excel, etc.)
5. Document any format-specific quirks or limitations

---

*Last Updated: January 22, 2026*
