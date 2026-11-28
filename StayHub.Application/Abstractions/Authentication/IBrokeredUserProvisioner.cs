namespace StayHub.Application.Abstractions.Authentication;

public interface IBrokeredUserProvisioner
{
    Task ProvisionAsync(
        string identityId,
        string email,
        string firstName,
        string lastName,
        CancellationToken cancellationToken = default);
}