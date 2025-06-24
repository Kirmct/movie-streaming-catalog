using MediatR;
using MovieStreaming.Catalog.Application.Interfaces;
using MovieStreaming.Catalog.Application.UseCases.Category.CreateCategory;
using MovieStreaming.Catalog.Domain.Repositories;
using MovieStreaming.Catalog.Infra.Data.EF;
using MovieStreaming.Catalog.Infra.Data.EF.Repositories;

namespace MovieStreaming.Catalog.Api.Configurations;

public static class UseCasesConfiguration
{
    public static IServiceCollection AddUseCases(
        this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<CreateCategory>();
        });

        services.AddRepositories();

        return services;
    }

    private static IServiceCollection AddRepositories(
        this IServiceCollection services)
    {
        services.AddTransient<ICategoryRepository, CategoryRepository>();
        services.AddTransient<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
