using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Connect.Data.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddConnectData(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ConnectDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("ConnectDb"),
                sql => sql.MigrationsAssembly(typeof(ConnectDbContext).Assembly.FullName)
            )
        );

        return services;
    }
}
