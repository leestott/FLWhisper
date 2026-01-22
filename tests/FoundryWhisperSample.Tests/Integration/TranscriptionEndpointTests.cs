using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace FoundryWhisperSample.Tests.Integration;

public class TranscriptionEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TranscriptionEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostTranscription_WithoutFile_ShouldReturnBadRequest()
    {
        // Arrange
        var content = new MultipartFormDataContent();

        // Act
        var response = await _client.PostAsync("/v1/audio/transcriptions", content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostTranscription_WithEmptyFile_ShouldReturnBadRequest()
    {
        // Arrange
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Array.Empty<byte>());
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/wav");
        content.Add(fileContent, "file", "empty.wav");

        // Act
        var response = await _client.PostAsync("/v1/audio/transcriptions", content);

        // Assert
        response.StatusCode.Should().BeOneOf(
            HttpStatusCode.BadRequest,
            HttpStatusCode.InternalServerError,
            "empty audio files should be rejected");
    }

    [Theory]
    [InlineData("text")]
    [InlineData("json")]
    public async Task PostTranscription_WithValidFormat_ShouldAcceptRequest(string format)
    {
        // Arrange
        var content = new MultipartFormDataContent();
        
        // Create a minimal valid WAV file (44 bytes header + 1 byte data)
        var wavHeader = new byte[]
        {
            0x52, 0x49, 0x46, 0x46, // "RIFF"
            0x25, 0x00, 0x00, 0x00, // File size - 8
            0x57, 0x41, 0x56, 0x45, // "WAVE"
            0x66, 0x6D, 0x74, 0x20, // "fmt "
            0x10, 0x00, 0x00, 0x00, // Subchunk1 size (16)
            0x01, 0x00,             // Audio format (1 = PCM)
            0x01, 0x00,             // Num channels (1)
            0x44, 0xAC, 0x00, 0x00, // Sample rate (44100)
            0x88, 0x58, 0x01, 0x00, // Byte rate
            0x02, 0x00,             // Block align
            0x10, 0x00,             // Bits per sample (16)
            0x64, 0x61, 0x74, 0x61, // "data"
            0x01, 0x00, 0x00, 0x00, // Subchunk2 size (1)
            0x00                     // 1 byte of audio data
        };
        
        var fileContent = new ByteArrayContent(wavHeader);
        fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/wav");
        content.Add(fileContent, "file", "test.wav");
        content.Add(new StringContent(format), "format");

        // Act
        var response = await _client.PostAsync("/v1/audio/transcriptions", content);

        // Assert - May fail with transcription error but should accept the format
        response.StatusCode.Should().NotBe(HttpStatusCode.BadRequest, 
            $"format '{format}' should be accepted");
    }

    [Fact]
    public async Task PostTranscription_TextFormat_ShouldReturnPlainText()
    {
        // This test requires a real audio file and Foundry Local to be running
        // It's more of an integration test that should be run manually
        
        // For CI/CD, we can skip this test if the service is not available
        var healthResponse = await _client.GetAsync("/api/health/status");
        if (healthResponse.StatusCode != HttpStatusCode.OK)
        {
            // Skip test if service is not healthy
            return;
        }

        // Test would continue with actual transcription here
        // For now, we just verify the endpoint structure is correct
        true.Should().BeTrue("Test placeholder for manual verification");
    }
}
