using StayHub.Application.Abstractions.Authentication;
using StayHub.Application.Abstractions.Messaging;

namespace StayHub.Application.Users.ExchangeOAuthCode;

public sealed record ExchangeOAuthCodeCommand(string Code, string RedirectUri) : ICommand<AccessTokenResponse>;