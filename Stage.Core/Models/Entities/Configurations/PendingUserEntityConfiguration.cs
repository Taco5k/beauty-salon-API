using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Stage.Core.Models.Entities.Configurations;

public class PendingUserEntityConfiguration : IEntityTypeConfiguration<PendingUser>
{
    public void Configure(EntityTypeBuilder<PendingUser> builder)
    {
        builder.HasIndex(e => e.Email)
            .IsUnique()
            .HasFilter("\"Email\" IS NOT NULL");
    }
}