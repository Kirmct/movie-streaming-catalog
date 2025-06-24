using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Application.UseCases.Category.CreateCategory;
using MovieStreaming.Catalog.Domain.Exceptions;
using MovieStreaming.Catalog.Infra.Data.EF;
using MovieStreaming.Catalog.Infra.Data.EF.Repositories;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Category.CreateCategory;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.CreateCategory;

[Collection(nameof(CreateCategoryTestFixture))]
public class CreateCategoryTest
{
    private readonly CreateCategoryTestFixture _fixture;

    public CreateCategoryTest(CreateCategoryTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(CreateCategory))]
    [Trait("Integration/Application", "CreateCategory - Use Cases")]
    public async void CreateCategory()
    {
        var dbContext = _fixture.CreateDbContext();
        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.CreateCategory(
            repository,
            unitOfWork
        );

        var input = _fixture.GetInput();

        var output = await useCase.Handle(input, CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(output.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(input.Description, dbCategory!.Description);
        Assert.Equal(input.IsActive, dbCategory!.IsActive);
        Assert.Equal(output.CreatedAt, dbCategory.CreatedAt);

        Assert.NotNull(output);
        Assert.Equal(input.Name, output.Name);
        Assert.Equal(input.Description, output.Description);
        Assert.Equal(input.IsActive, output.IsActive);
        Assert.True(output.Id != Guid.Empty);
        Assert.True(output.CreatedAt != default);
    }

    [Fact(DisplayName = nameof(CreateCategoryWithOnlyName))]
    [Trait("Integration/Application", "CreateCategory - Use Cases")]
    public async void CreateCategoryWithOnlyName()
    {
        var dbContext = _fixture.CreateDbContext();
        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.CreateCategory(
            repository,
            unitOfWork
        );

        var input = new CreateCategoryInput(_fixture.GetValidCategoryName());

        var output = await useCase.Handle(input, CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(output.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal("", dbCategory!.Description);
        Assert.True(dbCategory!.IsActive);
        Assert.Equal(output.CreatedAt, dbCategory.CreatedAt);

        Assert.NotNull(output);
        Assert.Equal(input.Name, output.Name);
        Assert.Equal("", input.Description);
        Assert.True(input.IsActive);
        Assert.True(output.Id != Guid.Empty);
        Assert.True(output.CreatedAt != default);
    }

    [Fact(DisplayName = nameof(CreateCategoryWithNameAndDescription))]
    [Trait("Integration/Application", "CreateCategory - Use Cases")]
    public async void CreateCategoryWithNameAndDescription()
    {
        var dbContext = _fixture.CreateDbContext();
        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.CreateCategory(
            repository,
            unitOfWork
        );

        var input = new CreateCategoryInput(
            _fixture.GetValidCategoryName(),
            _fixture.GetValidCategoryDescription()
        );

        var output = await useCase.Handle(input, CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(output.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(input.Description, dbCategory!.Description);
        Assert.True(dbCategory!.IsActive);
        Assert.Equal(output.CreatedAt, dbCategory.CreatedAt);

        Assert.NotNull(output);
        Assert.Equal(input.Name, output.Name);
        Assert.Equal(input.Description, output.Description);
        Assert.True(input.IsActive);
        Assert.True(output.Id != Guid.Empty);
        Assert.True(output.CreatedAt != default);
    }

    [Theory(DisplayName = nameof(ThrowWhenCantInstantiateAggregate))]
    [Trait("Integration/Application", "CreateCategory - Use Cases")]
    [MemberData(
        nameof(CreateCategoryTestDataGenerator.GetInvalidInputs),
        parameters: 4,
        MemberType = typeof(CreateCategoryTestDataGenerator)
    )]
    public async void ThrowWhenCantInstantiateAggregate(
        CreateCategoryInput input,
        string exceptionMessage)
    {
        var dbContext = _fixture.CreateDbContext();
        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.CreateCategory(
            repository,
            unitOfWork
        );

        Func<Task> task = async () => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<EntityValidationException>(task);
        Assert.Equal(exceptionMessage, exception.Message);

        var dbCategoriesList = _fixture.CreateDbContext(true).Categories.AsNoTracking();

        Assert.Empty(dbCategoriesList);
    }
}
