using Microsoft.AspNetCore.Identity;

namespace SportWearShop.Identity.Domain.Entities;

public sealed class ApplicationUser : IdentityUser
{
    public string? DisplayName { get; set; }

    public DateTime CreatedAtUtc { get; set; }
}
