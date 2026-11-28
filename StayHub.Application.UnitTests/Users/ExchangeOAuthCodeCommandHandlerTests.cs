using FluentAssertions;
using NSubstitute;
using StayHub.Application.Abstractions.Authentication;
using StayHub.Application.Users.ExchangeOAuthCode;
using StayHub.Domain.Abstractions;
using StayHub.Domain.Users;

namespace StayHub.Application.UnitTests.Users;

public class ExchangeOAuthCodeCommandHandlerTests
{
    private readonly ExchangeOAuthCodeCommandHandler _handler;
    private readonly IJwtService _jwtServiceMock = Substitute.For<IJwtService>();

    public ExchangeOAuthCodeCommandHandlerTests()
    {
        _handler = new ExchangeOAuthCodeCommandHandler(_jwtServiceMock);
    }

    private static ExchangeOAuthCodeCommand ValidCommand() =>
        new(Code: "auth-code-123", RedirectUri: "https://app.test/auth/callback");

    [Fact]
    public async Task Handle_Should_ReturnSuccessWithTokens_WhenJwtServiceSucceeds()
    {
        // Arrange
        var command = ValidCommand();
        var expectedResponse = new AccessTokenResponse("access-token", "refresh-token", 3600, "id-token");
        _jwtServiceMock
            .ExchangeAuthorizationCodeAsync(command.Code, command.RedirectUri, Arg.Any<CancellationToken>())
            .Returns(Result.Success(expectedResponse));

        // Act
        var result = await _handler.Handle(command, default);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be(expectedResponse);
    }

    [Fact]
    public async Task Handle_Should_ReturnFailure_WhenJwtServiceFails()
    {
        // Arrange
        var command = ValidCommand();
        _jwtServiceMock
            .ExchangeAuthorizationCodeAsync(command.Code, command.RedirectUri, Arg.Any<CancellationToken>())
            .Returns(Result.Failure<AccessTokenResponse>(AuthenticationErrors.InvalidCredentials));

        // Act
        var result = await _handler.Handle(command, default);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(AuthenticationErrors.InvalidCredentials);
    }

    [Fact]
    public async Task Handle_Should_PassCodeAndRedirectUri_ToJwtService()
    {
        // Arrange
        var command = ValidCommand();
        _jwtServiceMock
            .ExchangeAuthorizationCodeAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(new AccessTokenResponse("a", "r", 3600, "i")));

        // Act
        await _handler.Handle(command, default);

        // Assert
        await _jwtServiceMock.Received(1)
            .ExchangeAuthorizationCodeAsync(command.Code, command.RedirectUri, Arg.Any<CancellationToken>());
    }
}