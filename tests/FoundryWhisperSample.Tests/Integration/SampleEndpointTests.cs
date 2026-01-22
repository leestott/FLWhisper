using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;

namespace FoundryWhisperSample.Tests.Integration;

public class SampleEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SampleEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetSamples_ShouldReturnOk()
    {
        // Act
        var response = await _client.GetAsync("/api/samples");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetSamples_ShouldReturnJsonArray()
    {
        // Act
        var response = await _client.GetAsync("/api/samples");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.Content.Headers.ContentType?.MediaType
            .Should().Be("application/json");
        content.Should().StartWith("[");
        content.Should().EndWith("]");
        content.Should().Contain("patient_checkin_short.wav");
    }

    [Fact]
    public async Task GetSamples_ShouldReturnAllEightSamples()
    {
        // Act
        var response = await _client.GetAsync("/api/samples");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        content.Should().Contain("patient_checkin_short.wav");
        content.Should().Contain("initial_consultation.wav");
        content.Should().Contain("followup_visit.wav");
        content.Should().Contain("medical_history_comprehensive.wav");
        content.Should().Contain("treatment_plan_discussion.wav");
        content.Should().Contain("research_consent_interview.wav");
        content.Should().Contain("symptom_assessment_detailed.wav");
        content.Should().Contain("post_treatment_evaluation.wav");
    }

    [Fact]
    public async Task GetSampleFile_WithValidName_ShouldReturnAudioFile()
    {
        // Arrange
        var sampleName = "patient_checkin_short.wav";

        // Act
        var response = await _client.GetAsync($"/api/samples/{sampleName}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType?.MediaType
            .Should().Be("audio/wav");
    }

    [Fact]
    public async Task GetSampleFile_WithInvalidName_ShouldReturnNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/samples/nonexistent.wav");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("../../../etc/passwd")]
    [InlineData("..\\..\\..\\windows\\system32\\config\\sam")]
    [InlineData("../../Program.cs")]
    public async Task GetSampleFile_WithPathTraversal_ShouldReturnBadRequest(string maliciousPath)
    {
        // Act
        var response = await _client.GetAsync($"/api/samples/{maliciousPath}");

        // Assert
        response.StatusCode.Should().BeOneOf(
            HttpStatusCode.BadRequest, 
            HttpStatusCode.NotFound,
            "path traversal should be blocked");
    }
}
