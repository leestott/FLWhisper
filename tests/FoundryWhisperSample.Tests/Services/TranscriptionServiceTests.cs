using FluentAssertions;
using FoundryWhisperSample.Services;
using Microsoft.Extensions.Logging;
using Moq;

namespace FoundryWhisperSample.Tests.Services;

public class TranscriptionServiceTests
{
    private readonly Mock<ILogger<TranscriptionService>> _loggerMock;
    private readonly Mock<FoundryModelService> _foundryModelServiceMock;
    private readonly TranscriptionService _service;

    public TranscriptionServiceTests()
    {
        _loggerMock = new Mock<ILogger<TranscriptionService>>();
        _foundryModelServiceMock = new Mock<FoundryModelService>(
            Mock.Of<ILogger<FoundryModelService>>());
        _service = new TranscriptionService(
            _loggerMock.Object,
            _foundryModelServiceMock.Object);
    }

    [Fact]
    public async Task TranscribeAsync_WithNullFilePath_ShouldThrowArgumentNullException()
    {
        // Act
        Func<Task> act = async () => await _service.TranscribeAsync(null!);

        // Assert
        await act.Should().ThrowAsync<ArgumentNullException>()
            .WithParameterName("audioFilePath");
    }

    [Fact]
    public async Task TranscribeAsync_WithEmptyFilePath_ShouldThrowArgumentException()
    {
        // Act
        Func<Task> act = async () => await _service.TranscribeAsync(string.Empty);

        // Assert
        await act.Should().ThrowAsync<ArgumentException>()
            .WithParameterName("audioFilePath");
    }

    [Fact]
    public async Task TranscribeAsync_WithNonExistentFile_ShouldThrowFileNotFoundException()
    {
        // Arrange
        var nonExistentPath = Path.Combine(Path.GetTempPath(), "nonexistent_audio.wav");

        // Act
        Func<Task> act = async () => await _service.TranscribeAsync(nonExistentPath);

        // Assert
        await act.Should().ThrowAsync<FileNotFoundException>();
    }

    [Theory]
    [InlineData("whisper-medium")]
    [InlineData("whisper-large")]
    [InlineData(null)]
    public void TranscribeAsync_WithVariousModelAliases_ShouldAcceptValidInputs(string? modelAlias)
    {
        // Arrange
        var tempFile = Path.GetTempFileName();
        File.WriteAllText(tempFile, "dummy audio content");

        try
        {
            // Act - just verify it accepts the parameters without throwing immediately
            Action act = () => _service.TranscribeAsync(tempFile, modelAlias);

            // Assert
            act.Should().NotThrow<ArgumentException>();
        }
        finally
        {
            File.Delete(tempFile);
        }
    }
}
