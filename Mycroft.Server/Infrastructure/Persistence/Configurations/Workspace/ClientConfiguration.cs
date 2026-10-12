using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mycroft.Server.Domain.Entities.Identity;
using Mycroft.Server.Domain.Entities.Workspace;

namespace Mycroft.Server.Infrastructure.Persistence.Configurations.Workspace;

internal sealed class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    private const string TABLE_NAME = "Clients";

    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable(TABLE_NAME);

        builder.HasKey(client => client.Id);

        builder.Property(client => client.Id)
            .ValueGeneratedNever();

        builder.Property(client => client.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(client => client.OrganizationId)
            .IsRequired();

        builder.HasAlternateKey(client => new { client.Id, client.OrganizationId });

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(client => client.OrganizationId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}