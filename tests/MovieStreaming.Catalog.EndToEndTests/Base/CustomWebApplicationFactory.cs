using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using MovieStreaming.Catalog.Infra.Data.EF;

namespace MovieStreaming.Catalog.EndToEndTests.Base;
public class CustomWebApplicationFactory<TSstartup>
    : WebApplicationFactory<TSstartup>
    where TSstartup : class
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        //temos que ter o appsettings configurado
        builder.UseEnvironment("EndToEndTest"); //para usar banco de dados em container

        #region Banco em Memoria
        //builder.ConfigureTestServices(services =>
        //{
        //    var dbOptions = services.FirstOrDefault(
        //        x => x.ServiceType == typeof(
        //            DbContextOptions<AppDbContext>
        //        )
        //    );

        //    if (dbOptions is not null)
        //        services.Remove(dbOptions);

        //    services.AddDbContext<AppDbContext>(
        //        options =>
        //        {
        //            options.UseInMemoryDatabase("end2end-tests-db");
        //        });
        //});
        #endregion

        builder.ConfigureServices(services => 
        {  
            var serviceProvider = services.BuildServiceProvider();

            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider
                .GetService<AppDbContext>();

            if (context is null)
                ArgumentNullException.ThrowIfNull(context);

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
        });

        base.ConfigureWebHost(builder);
    }
}
