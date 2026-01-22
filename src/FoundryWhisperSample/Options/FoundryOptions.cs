namespace FoundryWhisperSample.Options;

public class FoundryOptions
{
    public const string SectionName = "Foundry";
    public string ModelAlias { get; set; } = "whisper-medium";
    public string LogLevel { get; set; } = "Debug";
}
