using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SportWearShop.Identity.Persistence.Seeders;

namespace SportWearShop.Identity.Persistence;

public static class ServiceCollectionExtension
{
    private const string ConnectionStringName = "DefaultConnection";

    public static IServiceCollection AddIdentityPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName);

        if (string.IsNullOrWhiteSpace(connectionString) || connectionString == "ConnectionString")
        {
            throw new InvalidOperationException(
                $"Set ConnectionStrings:{ConnectionStringName} before starting Identity.");
        }

        services.AddDbContext<AppIdentityDbContext>(options =>
        {
            options.UseMySQL(connectionString);
            options.UseOpenIddict();
            options.UseSeeding((context, _) => IdentitySeeder.Seed(context))
                   .UseAsyncSeeding((context, _, ct) => IdentitySeeder.SeedAsync(context, ct));
        });

        return services;
    }
}
