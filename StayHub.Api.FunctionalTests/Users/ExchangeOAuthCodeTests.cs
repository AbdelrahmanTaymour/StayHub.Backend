using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using StayHub.Api.Endpoints.Users;
using StayHub.Api.FunctionalTests.Infrastructure;

namespace StayHub.Api.FunctionalTests.Users;

public class ExchangeOAuthCodeTests(FunctionalTestWebAppFactory factory) : BaseFunctionalTest(factory)
{
    [Fact]
    public async Task OAuthCallback_ShouldReturnUnauthorized_WhenCodeIsInvalid()
    {
        // Arrange
        var request = new ExchangeOAuthCodeRequest("not-a-real-code", "https://app.test/auth/callback");

        // Act
        var response = await HttpClient.PostAsJsonAsync("api/v1/users/oauth/callback", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task OAuthCallback_ShouldSucceed_WhenNotAuthenticated()
    {
        // Arrange
        var request = new ExchangeOAuthCodeRequest("", "");

        // Act
        var response = await HttpClient.PostAsJsonAsync("api/v1/users/oauth/callback", request);

        // Assert — empty values should hit validation, not an auth wall
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Theory]
    [InlineData("", "https://app.test/auth/callback")]
    [InlineData("some-code", "")]
    public async Task OAuthCallback_ShouldReturnBadRequestWithValidationErrors_WhenRequestIsInvalid(
        string code, string redirectUri)
    {
        // Arrange
        var request = new ExchangeOAuthCodeRequest(code, redirectUri);

        // Act
        var response = await HttpClient.PostAsJsonAsync("api/v1/users/oauth/callback", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);

        var body = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>();
        body.Should().ContainKey("errors");
    }
}