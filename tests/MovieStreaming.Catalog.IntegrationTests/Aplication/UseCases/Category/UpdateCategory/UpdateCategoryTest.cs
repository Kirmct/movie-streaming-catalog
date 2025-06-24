using MovieStreaming.Catalog.Application.UseCases.Category.UpdateCategory;
using MovieStreaming.Catalog.Infra.Data.EF;
using MovieStreaming.Catalog.Infra.Data.EF.Repositories;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Category.UpdateCategory;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Application.Exceptions;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestPlatform.Utilities;
using MovieStreaming.Catalog.Domain.Exceptions;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.UpdateCategory;
[Collection(nameof(UpdateCategoryTestFixture))]
public class UpdateCategoryTest
{
    private readonly UpdateCategoryTestFixture _fixture;

    public UpdateCategoryTest(UpdateCategoryTestFixture fixture)
        => _fixture = fixture;

    [Theory(DisplayName = nameof(UpdateCategory))]
    [Trait("Integration/Application", "UpdateCategory - Use Cases")]
    [MemberData(
        nameof(UpdateCategoryTestDataGenerator.GetCategoriesToUpdate),
        parameters: 5,
        MemberType = typeof(UpdateCategoryTestDataGenerator)
    )]
    public async Task UpdateCategory(
        DomainEntity.Category exampleCategory, 
        UpdateCategoryInput input)
    {
        var dbContext = _fixture.CreateDbContext();
        await dbContext.AddRangeAsync(_fixture.GetExampleCategoryList());
        var tranckingInfo = await dbContext.AddAsync(exampleCategory);
        await dbContext.SaveChangesAsync();
        tranckingInfo.State = EntityState.Detached;

        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.UpdateCategory(
            repository,
            unitOfWork
        );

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
    }

    [Theory(DisplayName = nameof(UpdateCategoryWithoutProvidingIsActive))]
    [Trait("Integration/Application", "UpdateCategory - Use Cases")]
    [MemberData(
    nameof(UpdateCategoryTestDataGenerator.GetCategoriesToUpdate),
    parameters: 5,
    MemberType = typeof(UpdateCategoryTestDataGenerator)
    )]
    public async Task UpdateCategoryWithoutProvidingIsActive(
        DomainEntity.Category exampleCategory,
        UpdateCategoryInput exampleInput)
    {
        var input = new UpdateCategoryInput(
            exampleInput.Id,
            exampleInput.Name,
            exampleInput.Description);

        var dbContext = _fixture.CreateDbContext();
        await dbContext.AddRangeAsync(_fixture.GetExampleCategoryList());
        var tranckingInfo = await dbContext.AddAsync(exampleCategory);
        await dbContext.SaveChangesAsync();
        tranckingInfo.State = EntityState.Detached;

        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.UpdateCategory(
        repository,
        unitOfWork
        );

        var output = await useCase.Handle(input, CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(output.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(input.Description, dbCategory!.Description);
        Assert.Equal(exampleCategory.IsActive, dbCategory!.IsActive);
        Assert.Equal(output.CreatedAt, dbCategory.CreatedAt);

        Assert.NotNull(output);
        Assert.Equal(input.Name, output.Name);
        Assert.Equal(input.Description, output.Description);
        Assert.Equal(exampleCategory.IsActive, output.IsActive);
    }

    [Theory(DisplayName = nameof(UpdateCategoryOnlyName))]
    [Trait("Integration/Application", "UpdateCategory - Use Cases")]
    [MemberData(
        nameof(UpdateCategoryTestDataGenerator.GetCategoriesToUpdate),
        parameters: 5,
        MemberType = typeof(UpdateCategoryTestDataGenerator)
    )]
    public async Task UpdateCategoryOnlyName(
    DomainEntity.Category exampleCategory,
    UpdateCategoryInput exampleInput)
    {
        var input = new UpdateCategoryInput(
            exampleInput.Id,
            exampleInput.Name
        );

        var dbContext = _fixture.CreateDbContext();
        await dbContext.AddRangeAsync(_fixture.GetExampleCategoryList());
        var tranckingInfo = await dbContext.AddAsync(exampleCategory);
        await dbContext.SaveChangesAsync();
        tranckingInfo.State = EntityState.Detached;

        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.UpdateCategory(
        repository,
        unitOfWork
        );

        var output = await useCase.Handle(input, CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(output.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(exampleCategory.Description, dbCategory!.Description);
        Assert.Equal(exampleCategory.IsActive, dbCategory!.IsActive);

        Assert.NotNull(output);
        Assert.Equal(input.Name, output.Name);
        Assert.Equal(exampleCategory.Description, output.Description);
    }

    [Fact(DisplayName = nameof(ThroWhenCategoryNotFound))]
    [Trait("Integration/Application", "UpdateCategory - Use Cases")]
    public async Task ThroWhenCategoryNotFound()
    {
        var dbContext = _fixture.CreateDbContext();
        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var input = _fixture.GetValidInput();
             
        var useCase = new UseCase.UpdateCategory(
            repository,
            unitOfWork
        );

        var task = async () => await useCase.Handle(input, CancellationToken.None);

        await Assert.ThrowsAsync<NotFoundException>(task);       
    }

    [Theory(DisplayName = nameof(UpdateThrowsWhenCantInstantiateCategory))]
    [Trait("Integration/Application", "UpdateCategory - Use Cases")]
    [MemberData(
    nameof(UpdateCategoryTestDataGenerator.GetInvalidInputs),
    parameters: 5,
    MemberType = typeof(UpdateCategoryTestDataGenerator)
    )]
    public async Task UpdateThrowsWhenCantInstantiateCategory(    
    UpdateCategoryInput input,
    string expectedExceotuibNessage)
    {

        var dbContext = _fixture.CreateDbContext();
        var exampleCategories = _fixture.GetExampleCategoryList();
        await dbContext.AddRangeAsync(exampleCategories);        
        await dbContext.SaveChangesAsync();

        var repository = new CategoryRepository(dbContext);
        var unitOfWork = new UnitOfWork(dbContext);

        var useCase = new UseCase.UpdateCategory(
        repository,
        unitOfWork
        );

        input.Id = exampleCategories[0].Id;

        var task = async () 
            => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAnyAsync<EntityValidationException>(task);
        Assert.Equal(expectedExceotuibNessage, exception.Message);
    }
}
