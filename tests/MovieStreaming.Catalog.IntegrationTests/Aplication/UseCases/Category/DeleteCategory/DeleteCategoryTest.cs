using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Infra.Data.EF;
using MovieStreaming.Catalog.Infra.Data.EF.Repositories;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Category.DeleteCategory;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.DeleteCategory;
[Collection(nameof(DeleteCategoryTestFixture))]
public class DeleteCategoryTest
{
    private readonly DeleteCategoryTestFixture _fixture;

    public DeleteCategoryTest(DeleteCategoryTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(DeleteCategory))]
    [Trait("Integration/Application", "DeleteCategory - UseCases")]
    public async Task DeleteCategory()
    {
        var dbContext = _fixture.CreateDbContext();
        var respository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);
        var categoryExample = _fixture.GetExampleCategory();
        var exampleList = _fixture.GetExampleCategoryList(10);

        await dbContext.AddRangeAsync(exampleList);
        var tracking =  await dbContext.AddAsync(categoryExample);
        await dbContext.SaveChangesAsync();

        tracking.State = Microsoft.EntityFrameworkCore.EntityState.Detached;

        var input = new UseCase.DeleteCategoryInput(categoryExample.Id);

        var useCase = new UseCase.DeleteCategory(
            respository,
            unitOfWork
        );

        await useCase.Handle(input, CancellationToken.None);

        var assertDbContext = _fixture.CreateDbContext(true);
        var dbCategoryDeleted = await assertDbContext.Categories.FindAsync(categoryExample.Id);

        var categoriesList = await assertDbContext.Categories.ToListAsync();

        Assert.Null(dbCategoryDeleted);
        Assert.Equal(exampleList.Count, categoriesList.Count);
    }


    [Fact(DisplayName = nameof(ThrowWhenCategoryNotFound))]
    [Trait("Integration/Application", "DeleteCategory - UseCases")]
    public async Task ThrowWhenCategoryNotFound()
    {
        var dbContext = _fixture.CreateDbContext();
        var respository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);
        var exampleList = _fixture.GetExampleCategoryList(10);
        var exampleGuid = Guid.NewGuid();

        await dbContext.AddRangeAsync(exampleList);
        await dbContext.SaveChangesAsync();

        var input = new UseCase.DeleteCategoryInput(exampleGuid);

        var useCase = new UseCase.DeleteCategory(
            respository,
            unitOfWork
        );

        var task = async ()
            => await useCase.Handle(input, CancellationToken.None);

        await Assert.ThrowsAsync<NotFoundException>(task);       
    }
}
