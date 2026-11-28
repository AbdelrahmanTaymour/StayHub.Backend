using StayHub.Application.Abstractions.Authentication;
using StayHub.Application.Abstractions.Messaging;
using StayHub.Domain.Abstractions;

namespace StayHub.Application.Users.ExchangeOAuthCode;

internal sealed class ExchangeOAuthCodeCommandHandler(IJwtService jwtService)
    : ICommandHandler<ExchangeOAuthCodeCommand, AccessTokenResponse>
{
    public Task<Result<AccessTokenResponse>> Handle(ExchangeOAuthCodeCommand request,
        CancellationToken cancellationToken)
    {
        return jwtService.ExchangeAuthorizationCodeAsync(request.Code, request.RedirectUri, cancellationToken);
    }
}