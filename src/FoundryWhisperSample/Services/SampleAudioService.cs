using System.Speech.Synthesis;
using Microsoft.AspNetCore.Hosting;

namespace FoundryWhisperSample.Services;

public class SampleAudioService
{
    private readonly string _sampleDir;
    private readonly ILogger<SampleAudioService> _logger;

    private readonly (string File, string Text)[] _samples = new[]
    {
        ("patient_checkin_short.wav", "Doctor: Good morning, how are you feeling today? Patient: Much better, thank you. The pain has decreased significantly. Doctor: That's excellent news. Any side effects from the medication? Patient: None at all."),
        ("initial_consultation.wav", "Doctor: Hello, I'm Doctor Martinez. What brings you in today? Patient: I've been experiencing lower back pain for about two weeks. Doctor: Can you describe the pain? Patient: It's mostly in the morning, a dull ache."),
        ("followup_visit.wav", "Doctor: How have you been since starting treatment? Patient: Pain reduced significantly, about seventy percent better. Doctor: Any side effects? Patient: Mild nausea initially, but it subsided."),
        ("medical_history_comprehensive.wav", "Doctor: Let's review your medical history. Do you have any chronic conditions? Patient: Type two diabetes, diagnosed five years ago. Doctor: How do you manage it? Patient: Metformin daily and monitor blood sugar."),
        ("treatment_plan_discussion.wav", "Doctor: I recommend physical therapy twice a week for six weeks and an anti-inflammatory medication. Patient: Any side effects? Doctor: Mild stomach upset, take with food."),
        ("research_consent_interview.wav", "Doctor: Thank you for your interest in our research study. Patient: I'm happy to help. Doctor: You'd attend weekly sessions for twelve weeks, monitoring your symptoms."),
        ("symptom_assessment_detailed.wav", "Doctor: When did you first notice the pain? Patient: Three weeks ago after moving furniture. Doctor: Scale of one to ten? Patient: Five now, eight at first."),
        ("post_treatment_evaluation.wav", "Doctor: How are you feeling after treatment? Patient: Much better, pain almost gone. Doctor: Any residual symptoms? Patient: Occasional stiffness in the morning."),
    };

    public SampleAudioService(ILogger<SampleAudioService> logger, IWebHostEnvironment env)
    {
        _logger = logger;
        // Look for samples in the workspace root, not the build output
        var contentRoot = env.ContentRootPath;
        var workspaceRoot = Directory.GetParent(contentRoot)?.Parent?.FullName ?? contentRoot;
        _sampleDir = Path.Combine(workspaceRoot, "sample_audio", "SarahDemo");
        
        // Fallback to build output if workspace path doesn't exist
        if (!Directory.Exists(_sampleDir))
        {
            _sampleDir = Path.Combine(AppContext.BaseDirectory, "sample_audio", "SarahDemo");
        }
        
        Directory.CreateDirectory(_sampleDir);
    }

    public async Task EnsureSamplesAsync()
    {
        foreach (var (file, text) in _samples)
        {
            var path = Path.Combine(_sampleDir, file);
            if (File.Exists(path)) continue;
            try
            {
                using var synth = new SpeechSynthesizer();
                synth.Rate = -1; // slightly slower
                synth.Volume = 100;
                synth.SetOutputToWaveFile(path);
                synth.Speak(text);
                _logger.LogInformation("Generated sample audio: {File}", file);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to generate sample {File}", file);
            }
        }
    }

    public IEnumerable<FileInfo> ListSamples()
    {
        var di = new DirectoryInfo(_sampleDir);
        if (!di.Exists) yield break;
        foreach (var fi in di.GetFiles("*.wav")) yield return fi;
    }

    public FileInfo? GetSample(string name)
    {
        var path = Path.Combine(_sampleDir, name);
        return File.Exists(path) ? new FileInfo(path) : null;
    }
}
