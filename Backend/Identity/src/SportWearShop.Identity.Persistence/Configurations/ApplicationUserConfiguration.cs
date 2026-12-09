using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SportWearShop.Identity.Domain.Entities;

namespace SportWearShop.Identity.Persistence.Configurations;

internal sealed class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        // Id → token "sub" → Store.Customer.IdentitySubject (also utf8mb4_0900_bin)
        builder.Property(x => x.Id).HasMaxLength(255).UseCollation("utf8mb4_0900_bin");
        builder.Property(x => x.DisplayName).HasMaxLength(100);
        builder.Property(x => x.CreatedAtUtc)
            .HasColumnType("datetime(6)")
            .HasDefaultValueSql("(UTC_TIMESTAMP(6))");
    }
}
