namespace Mycroft.Server.Domain.Entities.Identity;

public sealed class Organization
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string? DomainName { get; private set; }
    public bool IsPersonal { get; private set; }
    public string? AzureDevOpsUrl { get; private set; }
    public string? AzureDevOpsPat { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private Organization()
    {
        Name = string.Empty;
    }

    /// <summary>
    /// Creates an organization with a domain configuration consistent with its account type.
    /// </summary>
    public Organization(
        Guid id,
        string name,
        string? domainName,
        bool isPersonal,
        string? azureDevOpsUrl = null)
    {
        ValidateDomainConfiguration(domainName, isPersonal);

        Id = id;
        Name = name;
        DomainName = domainName;
        IsPersonal = isPersonal;
        AzureDevOpsUrl = azureDevOpsUrl;
    }

    /// <summary>
    /// Updates the organization name and domain configuration.
    /// </summary>
    public void UpdateDetails(string name, string? domainName, bool isPersonal)
    {
        ValidateDomainConfiguration(domainName, isPersonal);

        Name = name;
        DomainName = domainName;
        IsPersonal = isPersonal;
    }

    private static void ValidateDomainConfiguration(string? domainName, bool isPersonal)
    {
        if (isPersonal != (domainName is null))
        {
            throw new ArgumentException(
                "Personal organizations must not have a domain, and corporate organizations must have one.",
                nameof(domainName));
        }
    }
}