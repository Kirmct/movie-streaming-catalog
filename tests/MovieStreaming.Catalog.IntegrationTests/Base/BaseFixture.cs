using Bogus;
using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Infra.Data.EF;

namespace MovieStreaming.Catalog.IntegrationTests.Base;
public class BaseFixture
{
    public BaseFixture()
    {
        Faker = new Faker("pt_BR");
    }

    protected Faker Faker { get; set; }

    public AppDbContext CreateDbContext(bool preserveData = false)
    {
        var context = new AppDbContext(
            new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase("integration-tests-db")
            .Options
        );

        if (!preserveData)
            context.Database.EnsureDeleted();

        return context;
    }

    public bool GetRandomBoolean()
        => new Random().NextDouble() < 0.5;
}
