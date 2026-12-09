using Microsoft.EntityFrameworkCore;
using SportWearShop.Identity.Domain.Constants;
using SportWearShop.Identity.Domain.Entities;

namespace SportWearShop.Identity.Persistence.Seeders;

internal static class IdentitySeeder
{
    public static void Seed(DbContext context)
        => SeedAsync(context, CancellationToken.None).GetAwaiter().GetResult();

    public static async Task SeedAsync(DbContext context, CancellationToken cancellationToken)
    {
        var roles = context.Set<ApplicationRole>();

        foreach (var name in RoleNames.All)
        {
            var normalized = name.ToUpperInvariant();
            if (!await roles.AnyAsync(r => r.NormalizedName == normalized, cancellationToken))
            {
                roles.Add(new ApplicationRole(name) { NormalizedName = normalized });
            }
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
