namespace SportWearShop.Identity.Domain.Constants;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";

    public static readonly IReadOnlyList<string> All = [Admin, Customer];
}
