using Microsoft.EntityFrameworkCore;
using UnitOfWorkInfra = MovieStreaming.Catalog.Infra.Data.EF;
namespace MovieStreaming.Catalog.IntegrationTests.InfraData.EF.UnitOfWork;

[Collection(nameof(UnitOfWorkTestFixture))]
public class UnitOfWorkTest
{
    private readonly UnitOfWorkTestFixture _fixture;

    public UnitOfWorkTest(UnitOfWorkTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(Commit))]
    [Trait("Integration/Infra.Data", "UnitOfWork - Persistence")]
    public async Task Commit()
    {
        var dbContext = _fixture.CreateDbContext();
        var exampleCategoriesList = _fixture.GetExampleCategoryList();
        await dbContext.AddRangeAsync(exampleCategoriesList, CancellationToken.None);

        var unitOfWork = new UnitOfWorkInfra.UnitOfWork(dbContext);
        await unitOfWork.Commit(CancellationToken.None);

        var assertDbContext = _fixture.CreateDbContext(true);
        var savedCategories = assertDbContext.Categories
            .AsNoTracking()
            .ToList();

        Assert.Equal(exampleCategoriesList.Count, savedCategories.Count);
    }

    [Fact(DisplayName = nameof(Rollback))]
    [Trait("Integration/Infra.Data", "UnitOfWork - Persistence")]
    public async Task Rollback()
    {
        var dbContext = _fixture.CreateDbContext();

        var unitOfWork = new UnitOfWorkInfra.UnitOfWork(dbContext);


        var exception = await Record.ExceptionAsync(
            () => unitOfWork.Rollback(CancellationToken.None)
        );

        Assert.Null(exception);
    }
}
