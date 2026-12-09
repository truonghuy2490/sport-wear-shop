using Microsoft.AspNetCore.Identity;

namespace SportWearShop.Identity.Domain.Entities;

public sealed class ApplicationRole : IdentityRole
{
    public ApplicationRole() { }

    public ApplicationRole(string roleName) : base(roleName) { }
}
