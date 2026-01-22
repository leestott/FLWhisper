using FluentAssertions;
using FoundryWhisperSample.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace FoundryWhisperSample.Tests.Services;

public class SampleAudioServiceTests
{
    private readonly Mock<ILogger<SampleAudioService>> _loggerMock;
    private readonly SampleAudioService _service;
    private readonly string _testOutputPath;

    public SampleAudioServiceTests()
    {
        _loggerMock = new Mock<ILogger<SampleAudioService>>();
        _testOutputPath = Path.Combine(Path.GetTempPath(), "test_samples");
        _service = new SampleAudioService(_loggerMock.Object);
    }

    [Fact]
    public async Task EnsureSamplesAsync_ShouldCreateAllSampleFiles()
    {
        // Arrange
        if (Directory.Exists(_testOutputPath))
        {
            Directory.Delete(_testOutputPath, true);
        }

        // Act
        await _service.EnsureSamplesAsync(_testOutputPath);

        // Assert
        Directory.Exists(_testOutputPath).Should().BeTrue();
        var files = Directory.GetFiles(_testOutputPath, "*.wav");
        files.Should().HaveCount(8, "there are 8 predefined sample scenarios");
    }

    [Fact]
    public async Task EnsureSamplesAsync_ShouldNotRecreateExistingFiles()
    {
        // Arrange
        if (Directory.Exists(_testOutputPath))
        {
            Directory.Delete(_testOutputPath, true);
        }
        await _service.EnsureSamplesAsync(_testOutputPath);
        var firstRunFiles = Directory.GetFiles(_testOutputPath)
            .Select(f => new FileInfo(f))
            .ToDictionary(f => f.Name, f => f.LastWriteTime);

        // Act
        await Task.Delay(100); // Ensure time difference
        await _service.EnsureSamplesAsync(_testOutputPath);

        // Assert
        var secondRunFiles = Directory.GetFiles(_testOutputPath)
            .Select(f => new FileInfo(f))
            .ToDictionary(f => f.Name, f => f.LastWriteTime);

        foreach (var kvp in firstRunFiles)
        {
            secondRunFiles[kvp.Key].Should().Be(kvp.Value, 
                $"file {kvp.Key} should not be recreated");
        }
    }

    [Fact]
    public void GetSamples_ShouldReturnAllSampleNames()
    {
        // Act
        var samples = _service.GetSamples();

        // Assert
        samples.Should().HaveCount(8);
        samples.Should().Contain(s => s.Contains("patient_checkin_short.wav"));
        samples.Should().Contain(s => s.Contains("initial_consultation.wav"));
        samples.Should().Contain(s => s.Contains("followup_visit.wav"));
    }

    [Fact]
    public void GetSamplePath_WithValidSampleName_ShouldReturnCorrectPath()
    {
        // Arrange
        var sampleName = "patient_checkin_short.wav";

        // Act
        var path = _service.GetSamplePath(sampleName);

        // Assert
        path.Should().EndWith(Path.Combine("SarahDemo", sampleName));
        Path.GetFileName(path).Should().Be(sampleName);
    }

    [Theory]
    [InlineData("patient_checkin_short.wav")]
    [InlineData("initial_consultation.wav")]
    [InlineData("medical_history_comprehensive.wav")]
    public void GetSamplePath_WithVariousSamples_ShouldReturnValidPaths(string sampleName)
    {
        // Act
        var path = _service.GetSamplePath(sampleName);

        // Assert
        path.Should().NotBeNullOrEmpty();
        path.Should().Contain("SarahDemo");
        Path.GetFileName(path).Should().Be(sampleName);
    }
}
