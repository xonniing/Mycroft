namespace Mycroft.Server.Domain.Entities.Identity;

public sealed class User
{
    public Guid Id { get; private set; }
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public string FullName { get; private set; }
    public UserRole Role { get; private set; }
    public AccountType AccountType { get; private set; }
    public Guid OrganizationId { get; private set; }
    public bool EmailNotificationsActive { get; private set; }
    public bool IsDeleted { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private User()
    {
        Email = string.Empty;
        PasswordHash = string.Empty;
        FullName = string.Empty;
    }

    /// <summary>
    /// Creates a user assigned to an organization. The account type and organization are immutable.
    /// </summary>
    public User(
        Guid id,
        string email,
        string passwordHash,
        string fullName,
        Guid organizationId,
        UserRole role = UserRole.Employee,
        AccountType accountType = AccountType.Corporate,
        bool emailNotificationsActive = true)
    {
        if (organizationId == Guid.Empty)
        {
            throw new ArgumentException("A user must belong to an organization.", nameof(organizationId));
        }

        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role));
        }

        if (!Enum.IsDefined(accountType))
        {
            throw new ArgumentOutOfRangeException(nameof(accountType));
        }

        Id = id;
        Email = email;
        PasswordHash = passwordHash;
        FullName = fullName;
        OrganizationId = organizationId;
        Role = role;
        AccountType = accountType;
        EmailNotificationsActive = emailNotificationsActive;
    }

    /// <summary>
    /// Marks the user as logically deleted.
    /// </summary>
    public void MarkDeleted()
    {
        IsDeleted = true;
    }
}