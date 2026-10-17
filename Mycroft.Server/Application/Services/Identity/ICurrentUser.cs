using Mycroft.Server.Domain.Entities.Identity;

namespace Mycroft.Server.Application.Services.Identity;

public interface ICurrentUser
{
    Guid UserId { get; }
    Guid OrganizationId { get; }
    UserRole Role { get; }
    AccountType AccountType { get; }
}