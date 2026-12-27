using FluentAssertions;
using Music.APIs.Spotify;
using NSubstitute;
using System.Net;

namespace Music.APIs.Tests;

[TestFixture]
internal sealed class SpotifyServiceTests
{
    private SpotifyService _spotifyService;
    private IHttpClientFactory _mockHttpClientFactory;

    [SetUp]
    public void Setup()
    {
        _mockHttpClientFactory = Substitute.For<IHttpClientFactory>();
    }

    private async Task SetupSpotifyService()
    {
        var json = await File.ReadAllTextAsync(Path.Combine(Environment.CurrentDirectory, "test_access_token.json"));
        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(json),
        };
        var mockHttpMessageHandler = new FakeHttpMessageHandler(response);

        var client = new HttpClient(mockHttpMessageHandler);
        _mockHttpClientFactory.CreateClient(Arg.Any<string>()).Returns(client);
        _spotifyService = new SpotifyService(_mockHttpClientFactory);
    }

    [Test]
    public async Task GetAccessTokenAsync_TokenReceived_ReturnsToken()
    {
        // Arrange
        // Act
        await SetupSpotifyService();
    }

    [Test]
    public async Task SearchTrackAsync_TrackFound_ReturnsTrack()
    {
        // Arrange
        await SetupSpotifyService();

        var json = await File.ReadAllTextAsync(Path.Combine(Environment.CurrentDirectory, "test_api_response.json"));

        var response = new HttpResponseMessage
        {
            StatusCode = HttpStatusCode.OK,
            Content = new StringContent(json),
        };
        var mockHttpMessageHandler = new FakeHttpMessageHandler(response);
        
        var client = new HttpClient(mockHttpMessageHandler);
        _mockHttpClientFactory.CreateClient(Arg.Any<string>()).Returns(client);

        // Act
        var output = await _spotifyService.SearchTrackAsync("fakeTrack");

        // Assert
        output.Should().NotBeNull();
        output?.Items.Should().HaveCount(1);
    }
}