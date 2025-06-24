using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Infra.Data.EF;

namespace MovieStreaming.Catalog.Api.Configurations;

public static class ConnectionsConfiguration
{
    public static IServiceCollection AddAppConections(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbConnection(configuration);

        return services;
    }

    private static IServiceCollection AddDbConnection(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        //para banco em memoria
        //services.AddDbContext<AppDbContext>(
        //    options => options.UseInMemoryDatabase("InMemory-DSV-Database")
        //);

        var connectionString = configuration.GetConnectionString("CatalogDb");

        services.AddDbContext<AppDbContext>(
            options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
        );

        return services;
    }
}
