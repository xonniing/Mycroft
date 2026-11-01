using FluentValidation;
using Mycroft.Server.Application.Contracts.Identity;
using Mycroft.Server.Application.Ports.Identity;
using Mycroft.Server.Application.Validators.Identity;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Repositories;

namespace Mycroft.Server.Application.Services.Identity;

public sealed class RegistrationService(
    IUserRegistrationRepository userRegistrationRepository,
    IPasswordHasher passwordHasher,
    IValidator<RegisterRequest> registerRequestValidator) : IRegistrationService
{
    public async Task<RegistrationResult> RegisterAsync(
        RegisterRequest request,
        CancellationToken cancellationToken = default)
    {
        await registerRequestValidator.ValidateAndThrowAsync(request, cancellationToken);

        Guid organizationId = Guid.NewGuid();
        string passwordHash = passwordHasher.Hash(request.Password);
        Organization organization = new(
            organizationId,
            $"{request.FullName}'s Workspace",
            domainName: null,
            isPersonal: true);
        User user = new(
            Guid.NewGuid(),
            request.Email,
            passwordHash,
            request.FullName,
            organizationId,
            UserRole.Admin,
            AccountType.Personal);

        bool created = await userRegistrationRepository.TryCreateAsync(
            organization,
            user,
            cancellationToken);

        return created ? RegistrationResult.Created : RegistrationResult.EmailAlreadyRegistered;
    }
}