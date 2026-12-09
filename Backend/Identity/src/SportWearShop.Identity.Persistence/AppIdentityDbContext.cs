using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportWearShop.Identity.Domain.Entities;

namespace SportWearShop.Identity.Persistence;

public sealed class AppIdentityDbContext(DbContextOptions<AppIdentityDbContext> options)
    : IdentityDbContext<ApplicationUser, ApplicationRole, string>(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);                // AspNetUsers, AspNetRoles, ...
        builder.UseCollation("utf8mb4_0900_ai_ci");   // same as Store
        builder.UseOpenIddict();                      // OpenIddictApplications, Tokens, ...
        builder.ApplyConfigurationsFromAssembly(typeof(AppIdentityDbContext).Assembly);
    }
}
