using FluentAssertions;
using StayHub.Application.IntegrationTests.Integration;
using StayHub.Application.Users.ExchangeOAuthCode;
using StayHub.Domain.Users;

namespace StayHub.Application.IntegrationTests.Users;

public class ExchangeOAuthCodeCommandHandlerTests(IntegrationTestWebAppFactory factory) : BaseIntegrationTest(factory)
{
    [Fact]
    public async Task ExchangeOAuthCode_ShouldReturnInvalidCredentials_WhenCodeIsInvalidOrExpired()
    {
        // Arrange — obtaining a real authorization code requires a live browser
        // redirect through Google, which this test suite cannot simulate.
        // This verifies the handler's real-Keycloak failure path instead.
        var command = new ExchangeOAuthCodeCommand("not-a-real-code", "https://app.test/auth/callback");

        // Act
        var result = await Sender.Send(command);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthenticationErrors.InvalidCredentials);
    }
}