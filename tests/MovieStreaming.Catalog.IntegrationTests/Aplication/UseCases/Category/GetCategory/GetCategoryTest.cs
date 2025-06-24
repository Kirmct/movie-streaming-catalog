using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Infra.Data.EF.Repositories;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Category.GetCategory;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.GetCategory;

[Collection(nameof(GetCategoryTestFixture))]
public class GetCategoryTest
{
    private readonly GetCategoryTestFixture _fixture;

    public GetCategoryTest(GetCategoryTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(GetCategory))]
    [Trait("Integration/Aplication", "GetCategory - Use Cases")]
    public async Task GetCategory()
    {
        var dbContext = _fixture.CreateDbContext();
        var respository = new CategoryRepository(dbContext);
        var exampleCategory = _fixture.GetExampleCategory();

        dbContext.Categories.Add(exampleCategory);
        await dbContext.SaveChangesAsync();

        var input = new UseCase.GetCategoryInput(exampleCategory.Id);
        var useCase = new UseCase.GetCategory(respository);

        var output = await useCase.Handle(input, CancellationToken.None);

        Assert.NotNull(output);
        Assert.Equal(exampleCategory.Name, output.Name);
        Assert.Equal(exampleCategory.Description, output.Description);
        Assert.Equal(exampleCategory.IsActive, output.IsActive);
        Assert.True(output.Id == exampleCategory.Id);
        Assert.True(output.CreatedAt == exampleCategory.CreatedAt);
    }

    [Fact(DisplayName = nameof(NotFoundExceptionWhenCategoryDoesntExist))]
    [Trait("Integration/Aplication", "GetCategory - Use Cases")]
    public async Task NotFoundExceptionWhenCategoryDoesntExist()
    {
        var dbContext = _fixture.CreateDbContext();
        var respository = new CategoryRepository(dbContext);
        var exampleCategory = _fixture.GetExampleCategory();

        dbContext.Categories.Add(exampleCategory);
        await dbContext.SaveChangesAsync();

        var exampleGuid = Guid.NewGuid();

        var input = new UseCase.GetCategoryInput(exampleGuid);
        var useCase = new UseCase.GetCategory(respository);

        var task = async ()
            => await useCase.Handle(input, CancellationToken.None);

        var result = await Assert.ThrowsAsync<NotFoundException>(task);
        Assert.Equal($"Category '{exampleGuid}' not found.", result.Message);
    }
}
