using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OpenIddict.EntityFrameworkCore.Models;

namespace SportWearShop.Identity.Persistence.Configurations;

// MySQL InnoDB index limit = 3072 bytes, utf8mb4 = 4 bytes/char.
// OpenIddict Ids are GUID strings (36 chars); 100 keeps composite indexes small.
internal static class OpenIddictKeyLength
{
    public const int Value = 100;
}

internal sealed class OpenIddictApplicationConfiguration
    : IEntityTypeConfiguration<OpenIddictEntityFrameworkCoreApplication>
{
    public void Configure(EntityTypeBuilder<OpenIddictEntityFrameworkCoreApplication> builder)
    {
        builder.Property(x => x.Id).HasMaxLength(OpenIddictKeyLength.Value);
    }
}

internal sealed class OpenIddictAuthorizationConfiguration
    : IEntityTypeConfiguration<OpenIddictEntityFrameworkCoreAuthorization>
{
    public void Configure(EntityTypeBuilder<OpenIddictEntityFrameworkCoreAuthorization> builder)
    {
        builder.Property(x => x.Id).HasMaxLength(OpenIddictKeyLength.Value);
        builder.Property("ApplicationId").HasMaxLength(OpenIddictKeyLength.Value);
    }
}

internal sealed class OpenIddictScopeConfiguration
    : IEntityTypeConfiguration<OpenIddictEntityFrameworkCoreScope>
{
    public void Configure(EntityTypeBuilder<OpenIddictEntityFrameworkCoreScope> builder)
    {
        builder.Property(x => x.Id).HasMaxLength(OpenIddictKeyLength.Value);
    }
}

internal sealed class OpenIddictTokenConfiguration
    : IEntityTypeConfiguration<OpenIddictEntityFrameworkCoreToken>
{
    public void Configure(EntityTypeBuilder<OpenIddictEntityFrameworkCoreToken> builder)
    {
        builder.Property(x => x.Id).HasMaxLength(OpenIddictKeyLength.Value);
        builder.Property("ApplicationId").HasMaxLength(OpenIddictKeyLength.Value);
        builder.Property("AuthorizationId").HasMaxLength(OpenIddictKeyLength.Value);
    }
}
