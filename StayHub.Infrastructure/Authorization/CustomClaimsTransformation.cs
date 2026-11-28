using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using StayHub.Application.Abstractions.Authentication;
using StayHub.Infrastructure.Authentication;

namespace StayHub.Infrastructure.Authorization;

internal sealed class CustomClaimsTransformation(
    AuthorizationService authorizationService,
    IServiceScopeFactory serviceScopeFactory)
    : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.HasClaim(claim => claim.Type == ClaimTypes.Role) &&
            principal.HasClaim(claim => claim.Type == JwtRegisteredClaimNames.Sub))
        {
            return principal;
        }

        var identityId = principal.GetIdentityId();

        var userRoles = await authorizationService.GetRolesForUserAsync(identityId);

        if (userRoles is null)
        {
            await ProvisionUserFromClaimsAsync(principal, identityId);

            userRoles = await authorizationService.GetRolesForUserAsync(identityId);

            if (userRoles is null) return principal;
        }

        var claimsIdentity = new ClaimsIdentity();

        claimsIdentity.AddClaim(new Claim(JwtRegisteredClaimNames.Sub, userRoles.Id.ToString()));

        foreach (var role in userRoles.Roles) claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, role.Name));

        principal.AddIdentity(claimsIdentity);

        return principal;
    }

    private async Task ProvisionUserFromClaimsAsync(ClaimsPrincipal principal, string identityId)
    {
        var email = principal.FindFirstValue(JwtRegisteredClaimNames.Email)
                    ?? principal.FindFirstValue(ClaimTypes.Email);

        if (string.IsNullOrWhiteSpace(email)) return;

        var givenName = principal.FindFirstValue(JwtRegisteredClaimNames.GivenName)
                        ?? principal.FindFirstValue(ClaimTypes.GivenName)
                        ?? "Google";
        var familyName = principal.FindFirstValue(JwtRegisteredClaimNames.FamilyName)
                         ?? principal.FindFirstValue(ClaimTypes.Surname)
                         ?? "User";

        using var scope = serviceScopeFactory.CreateScope();
        var provisioner = scope.ServiceProvider.GetRequiredService<IBrokeredUserProvisioner>();

        await provisioner.ProvisionAsync(identityId, email, givenName, familyName);
    }
}