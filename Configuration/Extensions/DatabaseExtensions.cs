using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Configuration.Options;

namespace Configuration.Extensions;
public static class DatabaseExtensions
{
    public static IServiceCollection AddDatabaseConnections(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DbConnectionSetsOptions>(options =>
        configuration.GetSection(DbConnectionSetsOptions.Position).Bind(options));
        services.AddSingleton<DatabaseConnections>();

        return services;
    }
}