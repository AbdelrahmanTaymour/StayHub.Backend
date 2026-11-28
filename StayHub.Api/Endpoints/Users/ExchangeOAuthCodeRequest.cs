namespace StayHub.Api.Endpoints.Users;

public sealed record ExchangeOAuthCodeRequest(string Code, string RedirectUri);