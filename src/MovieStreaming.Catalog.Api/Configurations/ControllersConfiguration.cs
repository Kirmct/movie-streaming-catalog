using MovieStreaming.Catalog.Api.Configurations.Policies;
using MovieStreaming.Catalog.Api.Filters;

namespace MovieStreaming.Catalog.Api.Configurations;

public static class ControllersConfiguration
{
    public static IServiceCollection AddAndConfigureControllers(
        this IServiceCollection services)
    {
        services
            .AddControllers(options 
                => options.Filters.Add(typeof(ApiGlobalExceptionFilter))
            )
            //adding snake case policy
            .AddJsonOptions(jsonOptions =>
            {
                jsonOptions.JsonSerializerOptions.PropertyNamingPolicy
                    = new JsonSnakeCasePolicy();
            })
            ;
        services.AddDocumentation();

        return services;
    }

    private static IServiceCollection AddDocumentation(
        this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        return services;
    }

    public static WebApplication UserDocumentation(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }
        return app;
    }
}
