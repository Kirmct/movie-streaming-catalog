using Bogus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MovieStreaming.Catalog.Infra.Data.EF;

namespace MovieStreaming.Catalog.EndToEndTests.Base;
public class BaseFixture
{
    public BaseFixture()
    {
        Faker = new Faker("pt_BR");
        WebAppFactory = new CustomWebApplicationFactory<Program>();
        HttpClient = WebAppFactory.CreateClient();
        ApiClient = new ApiClient(HttpClient);

        //para banco de dados em container temos que pegar as configs do appsettings
        var configuration = WebAppFactory.Services
            .GetService(typeof(IConfiguration));

        if (configuration is null)
            ArgumentNullException.ThrowIfNull(configuration);

        _dbConnectionString = ((IConfiguration)configuration)
            .GetConnectionString("CatalogDb");
    }

    protected Faker Faker { get; set; }
    public ApiClient ApiClient { get; set; }
    public CustomWebApplicationFactory<Program> WebAppFactory { get; set; }
    public HttpClient HttpClient { get; set; }
    private readonly string _dbConnectionString;

    //ESTA PARA UASR BANCO DE DADOS IN-MEMORY
    //public AppDbContext CreateDbContext()
    //{
    //    var context = new AppDbContext(
    //        new DbContextOptionsBuilder<AppDbContext>()
    //        .UseInMemoryDatabase("end2end-tests-db")
    //        .Options
    //    );

    //    return context;
    //}

    //TEMOS QUE ADICIONAR OS DADOS DE CONEXAO NA APPSETTINGS
    public AppDbContext CreateDbContext()
    {
        var context = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>()
            .UseMySql(_dbConnectionString, ServerVersion.AutoDetect(_dbConnectionString))
            .Options
        );

        return context;
    }

    public void CleanPersistence()
    {
        var context = CreateDbContext();
        context.Database.EnsureDeleted();
        context.Database.EnsureCreated();
    }
}
