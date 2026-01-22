using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Logging;

namespace FoundryWhisperSample.Services;

public class TranscriptionService
{
    private readonly FoundryModelService _modelService;
    private readonly ILogger<TranscriptionService> _logger;

    public TranscriptionService(FoundryModelService modelService, ILogger<TranscriptionService> logger)
    {
        _modelService = modelService;
        _logger = logger;
    }

    public async Task<object> TranscribeAsync(string filePath, string? modelAlias = null)
    {
        var model = await _modelService.GetModelAsync(modelAlias);
        await _modelService.EnsureModelLoadedAsync(model);

        var audioClient = await model.GetAudioClientAsync() ?? throw new Exception("Failed to get audio client.");
        _logger.LogInformation("Transcribing {FilePath} with model {Model}", filePath, model.Id);

        // NOTE: Microsoft.AI.Foundry.Local v0.8.2.1 does not support verbose JSON or timestamp output
        // The response only contains the transcribed text without segment-level timestamps
        var response = await audioClient.TranscribeAudioAsync(filePath);
        return response;
    }
}
