using Microsoft.AI.Foundry.Local;
using Microsoft.Extensions.Options;
using FoundryWhisperSample.Options;

namespace FoundryWhisperSample.Services;

public class FoundryModelService
{
    private readonly ILogger<FoundryModelService> _logger;
    private readonly ILoggerFactory _loggerFactory;
    private readonly FoundryOptions _options;
    private bool _initialized;

    public FoundryModelService(IOptions<FoundryOptions> options, ILogger<FoundryModelService> logger, ILoggerFactory loggerFactory)
    {
        _logger = logger;
        _loggerFactory = loggerFactory;
        _options = options.Value;
    }

    public async Task InitializeAsync()
    {
        if (_initialized) return;
        _logger.LogInformation("Initializing Foundry Local Manager");

        var userHome = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        var cachePath = Path.Combine(userHome, ".foundry", "cache");
        var config = new Configuration
        {
            AppName = "FoundryWhisperSample",
            LogLevel = Enum.TryParse<Microsoft.AI.Foundry.Local.LogLevel>(_options.LogLevel, true, out var lvl) ? lvl : Microsoft.AI.Foundry.Local.LogLevel.Information,
            ModelCacheDir = cachePath
        };

        await FoundryLocalManager.CreateAsync(config, _loggerFactory.CreateLogger("FoundryLocal"));
        var mgr = FoundryLocalManager.Instance;

        _logger.LogInformation("Ensuring execution providers downloaded...");
        await mgr.EnsureEpsDownloadedAsync();
        _initialized = true;
    }

    public async Task<Model> GetModelAsync(string? aliasOrId = null)
    {
        await InitializeAsync();
        var mgr = FoundryLocalManager.Instance;
        var catalog = await mgr.GetCatalogAsync() ?? throw new Exception("Failed to get catalog");
        var alias = string.IsNullOrWhiteSpace(aliasOrId) ? _options.ModelAlias : aliasOrId;
        var model = await catalog.GetModelAsync(alias) ?? throw new Exception($"Model '{alias}' not found.");
        return model;
    }

    public async Task EnsureModelLoadedAsync(Model model)
    {
        // Prefer CPU variant
        var cpuVariant = model.Variants.FirstOrDefault(v => v.Info.Runtime?.DeviceType == DeviceType.CPU);
        if (cpuVariant != null)
        {
            model.SelectVariant(cpuVariant);
        }

        _logger.LogInformation("Downloading model {ModelId} if needed...", model.Id);
        await model.DownloadAsync(progress => { if (progress % 10 == 0) Console.Write("."); });
        _logger.LogInformation("Loading model {ModelId}...", model.Id);
        await model.LoadAsync();
    }
}
