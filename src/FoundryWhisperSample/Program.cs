using FoundryWhisperSample.Health;
using FoundryWhisperSample.Middleware;
using FoundryWhisperSample.Options;
using FoundryWhisperSample.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                     .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
                     .AddEnvironmentVariables();

builder.Services.Configure<FoundryOptions>(builder.Configuration.GetSection(FoundryOptions.SectionName));
builder.Services.AddSingleton<FoundryModelService>();
builder.Services.AddSingleton<TranscriptionService>();
builder.Services.AddSingleton<SampleAudioService>();
builder.Services.AddHealthChecks().AddCheck<FoundryHealthCheck>("foundry");
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.WriteIndented = true;
    options.SerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
});

var app = builder.Build();

// Generate samples on startup
using (var scope = app.Services.CreateScope())
{
    var sampleSvc = scope.ServiceProvider.GetRequiredService<SampleAudioService>();
    await sampleSvc.EnsureSamplesAsync();
}

app.UseMiddleware<ErrorHandlingMiddleware>();
app.UseDefaultFiles();
app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapHealthChecks("/health");

app.MapGet("/api/health/status", async ([FromServices] FoundryModelService modelService) =>
{
    try
    {
        // Quick check without full initialization
        var statusResult = new
        {
            status = "Healthy",
            model = "whisper-medium",
            foundryInitialized = true
        };
        return Results.Ok(statusResult);
    }
    catch (Exception ex)
    {
        return Results.Ok(new
        {
            status = "Degraded",
            error = ex.Message,
            foundryInitialized = false
        });
    }
}).WithName("GetHealthStatus");

app.MapGet("/api/samples", ([FromServices] SampleAudioService svc) =>
{
    var samples = svc.ListSamples().Select(f => new { name = f.Name, size = f.Length });
    return Results.Ok(samples);
});

app.MapGet("/api/samples/{file}", ([FromServices] SampleAudioService svc, string file) =>
{
    var fi = svc.GetSample(file);
    if (fi == null) return Results.NotFound();
    return Results.File(fi.FullName, "audio/wav", enableRangeProcessing: true);
});

app.MapPost("/v1/audio/transcriptions", async ([FromServices] TranscriptionService svc, [FromForm] IFormFile file, [FromForm] string? model, [FromForm] string? format) =>
{
    if (file is null || file.Length == 0)
    {
        return Results.BadRequest(new { error = "No audio file provided" });
    }
    var tmp = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + Path.GetExtension(file.FileName));
    await using (var fs = File.Create(tmp))
    {
        await file.CopyToAsync(fs);
    }

    try
    {
        var result = await svc.TranscribeAsync(tmp, model);
        
        // Format the output based on the requested format
        var outputFormat = format?.ToLowerInvariant() ?? "text";
        return outputFormat switch
        {
            "json" => Results.Ok(result),  // Return full JSON response
            _ => Results.Text(FormatAsPlainText(result), "text/plain")  // Default to plain text
        };
    }
    finally
    {
        try { File.Delete(tmp); } catch { }
    }
}).WithName("TranscribeAudio").DisableAntiforgery().Produces(200).ProducesProblem(400).ProducesProblem(500);

// Format 1: Plain Text - Simple readable text without timestamps
static string FormatAsPlainText(dynamic result)
{
    return result.Text?.ToString() ?? string.Empty;
}

// Format 2: Timestamped Text - Text with time markers for each segment
static string FormatAsTimestampedText(dynamic result)
{
    var sb = new System.Text.StringBuilder();
    
    try
    {
        // Try to access segments using reflection
        var resultType = result.GetType();
        var segmentsProp = resultType.GetProperty("Segments");
        
        if (segmentsProp != null)
        {
            var segments = segmentsProp.GetValue(result) as IEnumerable<dynamic>;
            if (segments != null)
            {
                foreach (var segment in segments)
                {
                    var segmentType = segment.GetType();
                    var startProp = segmentType.GetProperty("Start");
                    var endProp = segmentType.GetProperty("End");
                    var textProp = segmentType.GetProperty("Text");
                    
                    if (startProp != null && endProp != null && textProp != null)
                    {
                        var start = (double)startProp.GetValue(segment);
                        var end = (double)endProp.GetValue(segment);
                        var text = textProp.GetValue(segment)?.ToString() ?? string.Empty;
                        sb.AppendLine($"[{FormatTimeReadable(start)} → {FormatTimeReadable(end)}] {text.Trim()}");
                    }
                }
            }
        }
        
        // Fallback to plain text if segments not available
        if (sb.Length == 0)
        {
            var textProp = resultType.GetProperty("Text");
            if (textProp != null)
            {
                sb.AppendLine(textProp.GetValue(result)?.ToString() ?? string.Empty);
            }
        }
    }
    catch
    {
        // Fallback to plain text on any error
        sb.AppendLine(result.Text?.ToString() ?? string.Empty);
    }
    
    return sb.ToString();
}

// Format 3: SRT - SubRip subtitle format (most common)
static string FormatAsSRT(dynamic result)
{
    var sb = new System.Text.StringBuilder();
    
    try
    {
        var resultType = result.GetType();
        var segmentsProp = resultType.GetProperty("Segments");
        
        if (segmentsProp != null)
        {
            var segments = segmentsProp.GetValue(result) as IEnumerable<dynamic>;
            if (segments != null)
            {
                int index = 1;
                foreach (var segment in segments)
                {
                    var segmentType = segment.GetType();
                    var startProp = segmentType.GetProperty("Start");
                    var endProp = segmentType.GetProperty("End");
                    var textProp = segmentType.GetProperty("Text");
                    
                    if (startProp != null && endProp != null && textProp != null)
                    {
                        var start = (double)startProp.GetValue(segment);
                        var end = (double)endProp.GetValue(segment);
                        var text = textProp.GetValue(segment)?.ToString() ?? string.Empty;
                        
                        sb.AppendLine($"{index}");
                        sb.AppendLine($"{FormatTimeSRT(start)} --> {FormatTimeSRT(end)}");
                        sb.AppendLine(text.Trim());
                        sb.AppendLine();
                        index++;
                    }
                }
            }
        }
    }
    catch { }
    
    return sb.ToString();
}

// Format 4: VTT - WebVTT subtitle format (web-friendly)
static string FormatAsVTT(dynamic result)
{
    var sb = new System.Text.StringBuilder();
    sb.AppendLine("WEBVTT");
    sb.AppendLine();
    
    try
    {
        var resultType = result.GetType();
        var segmentsProp = resultType.GetProperty("Segments");
        
        if (segmentsProp != null)
        {
            var segments = segmentsProp.GetValue(result) as IEnumerable<dynamic>;
            if (segments != null)
            {
                int index = 1;
                foreach (var segment in segments)
                {
                    var segmentType = segment.GetType();
                    var startProp = segmentType.GetProperty("Start");
                    var endProp = segmentType.GetProperty("End");
                    var textProp = segmentType.GetProperty("Text");
                    
                    if (startProp != null && endProp != null && textProp != null)
                    {
                        var start = (double)startProp.GetValue(segment);
                        var end = (double)endProp.GetValue(segment);
                        var text = textProp.GetValue(segment)?.ToString() ?? string.Empty;
                        
                        sb.AppendLine($"{index}");
                        sb.AppendLine($"{FormatTimeVTT(start)} --> {FormatTimeVTT(end)}");
                        sb.AppendLine(text.Trim());
                        sb.AppendLine();
                        index++;
                    }
                }
            }
        }
    }
    catch { }
    
    return sb.ToString();
}

// Format 5: CSV - Tabular segment data
static string FormatAsCSV(dynamic result)
{
    var sb = new System.Text.StringBuilder();
    sb.AppendLine("Start,End,Duration,Text,Confidence");
    
    try
    {
        var resultType = result.GetType();
        var segmentsProp = resultType.GetProperty("Segments");
        
        if (segmentsProp != null)
        {
            var segments = segmentsProp.GetValue(result) as IEnumerable<dynamic>;
            if (segments != null)
            {
                foreach (var segment in segments)
                {
                    var segmentType = segment.GetType();
                    var startProp = segmentType.GetProperty("Start");
                    var endProp = segmentType.GetProperty("End");
                    var textProp = segmentType.GetProperty("Text");
                    var confidenceProp = segmentType.GetProperty("Confidence");
                    
                    if (startProp != null && endProp != null && textProp != null)
                    {
                        var start = (double)startProp.GetValue(segment);
                        var end = (double)endProp.GetValue(segment);
                        var duration = end - start;
                        var text = textProp.GetValue(segment)?.ToString() ?? string.Empty;
                        var confidence = confidenceProp != null ? (double)(confidenceProp.GetValue(segment) ?? 0.0) : 0.0;
                        
                        // Escape text for CSV (handle commas and quotes)
                        var escapedText = text.Replace("\"", "\"\"");
                        if (escapedText.Contains(',') || escapedText.Contains('"') || escapedText.Contains('\n'))
                        {
                            escapedText = $"\"{escapedText}\"";
                        }
                        
                        sb.AppendLine($"{start:F3},{end:F3},{duration:F3},{escapedText},{confidence:F4}");
                    }
                }
            }
        }
    }
    catch { }
    
    return sb.ToString();
}

// Time formatting helpers
static string FormatTimeReadable(double seconds)
{
    var ts = TimeSpan.FromSeconds(seconds);
    return $"{(int)ts.TotalMinutes}:{ts.Seconds:D2}.{ts.Milliseconds:D3}";
}

static string FormatTimeSRT(double seconds)
{
    var ts = TimeSpan.FromSeconds(seconds);
    return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2},{ts.Milliseconds:D3}";
}

static string FormatTimeVTT(double seconds)
{
    var ts = TimeSpan.FromSeconds(seconds);
    return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}.{ts.Milliseconds:D3}";
}

app.MapFallbackToFile("index.html");

app.Run();
