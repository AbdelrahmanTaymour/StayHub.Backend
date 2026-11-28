using StayHub.Application.Abstractions.Authentication;
using StayHub.Application.Abstractions.Clock;
using StayHub.Domain.Abstractions;
using StayHub.Domain.Users;

namespace StayHub.Infrastructure.Authentication;

internal sealed class BrokeredUserProvisioner(
    IUserRepository userRepository,
    IUserProfileRepository userProfileRepository,
    IUnitOfWork unitOfWork,
    IDateTimeProvider dateTimeProvider) : IBrokeredUserProvisioner
{
    public async Task ProvisionAsync(
        string identityId,
        string email,
        string firstName,
        string lastName,
        CancellationToken cancellationToken = default)
    {
        var existing = await userRepository.GetByIdentityIdAsync(identityId, cancellationToken);
        if (existing is not null) return; // race-safety: another request already provisioned it

        var emailResult = Domain.Users.Email.Create(email);
        if (emailResult.IsFailure) return;

        var isUnique = await userRepository.IsEmailUniqueAsync(emailResult.Value, cancellationToken);
        // An email/password account already exists for this email - Keycloak's own account-linking
        // already pointed this broker identity at that account, so no need to create a duplicate local user.
        if (!isUnique) return;

        var user = User.Create(
            new FirstName(firstName),
            new LastName(lastName),
            emailResult.Value,
            dateTimeProvider.UtcNow);

        user.SetIdentityId(identityId);

        userRepository.Add(user);

        var profile = UserProfile.Create(user.Id, dateTimeProvider.UtcNow);
        userProfileRepository.Add(profile);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}