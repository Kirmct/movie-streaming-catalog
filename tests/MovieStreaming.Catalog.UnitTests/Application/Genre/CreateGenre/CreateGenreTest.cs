using Moq;
using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Domain.Exceptions;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Genre.CreateGenre;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.CreateGenre;

[Collection(nameof(CreateGenreTestFixture))]
public class CreateGenreTest
{
    private readonly CreateGenreTestFixture _fixture;

    public CreateGenreTest(CreateGenreTestFixture fixture)
    => _fixture = fixture;

    [Fact(DisplayName = nameof(Create))]
    [Trait("Application", "CreateGenre - Use Cases")]
    public async Task Create()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var useCase = new UseCase.CreateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        var input = _fixture.GetExampleInput();

        var output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            repository => repository.Insert(
                It.IsAny<DomainEntity.Genre>(),
                It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            uow => uow.Commit(It.IsAny<CancellationToken>()),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.NotEqual(default, output.Id);
        Assert.Equal(input.Name, output.Name);
        Assert.Equal(input.IsActive, output.IsActive);
        Assert.Equal(0, output.Categories.Count);
        Assert.NotEqual(default, output.CreatedAt);
    }

    [Fact(DisplayName = nameof(CreateWithRelatedCategories))]
    [Trait("Application", "CreateGenre - Use Cases")]
    public async Task CreateWithRelatedCategories()
    {
        var input = _fixture.GetExampleInputWithCategories();

        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        categoryRepositoryMock.Setup(
            x => x.GetIdsListByIds(
                It.IsAny<List<Guid>>(),
                It.IsAny<CancellationToken>())
        ).ReturnsAsync(
            input.CategoriesIds!.AsReadOnly()
        );

        var useCase = new UseCase.CreateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );


        var output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            repository => repository.Insert(
                It.IsAny<DomainEntity.Genre>(),
                It.IsAny<CancellationToken>()
                ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            uow => uow.Commit(It.IsAny<CancellationToken>()),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.NotEqual(default, output.Id);
        Assert.Equal(input.Name, output.Name);
        Assert.Equal(input.IsActive, output.IsActive);
        Assert.Equal(input.CategoriesIds?.Count ?? 0, output.Categories.Count);

        input.CategoriesIds?.ForEach(id =>
            Assert.Contains(id, output.Categories)
        );

        Assert.NotEqual(default, output.CreatedAt);
    }

    [Fact(DisplayName = nameof(CreateThrowWhenRelatedCategoryNotFound))]
    [Trait("Application", "CreateGenre - Use Cases")]
    public async Task CreateThrowWhenRelatedCategoryNotFound()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var input = _fixture.GetExampleInputWithCategories();
        var exampleGuid = input.CategoriesIds![^1];

        categoryRepositoryMock.Setup(
            x => x.GetIdsListByIds(
                It.IsAny<List<Guid>>(),
                It.IsAny<CancellationToken>())
        ).ReturnsAsync(
            input.CategoriesIds
                .FindAll(x => x != exampleGuid)
                .AsReadOnly()
        );

        var useCase = new UseCase.CreateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        var action = async () => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAnyAsync<RelatedAggregateException>(action);

        categoryRepositoryMock.Verify(
            x => x.GetIdsListByIds(
                It.IsAny<List<Guid>>(),
                It.IsAny<CancellationToken>()),
            Times.Once()
        );

        Assert.Equal($"Related category Id (or Ids) not found: {exampleGuid}", exception.Message);
    }

    [Theory(DisplayName = nameof(ThrowWhenNameIsInvalid))]
    [Trait("Application", "CreateGenre - Use Cases")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task ThrowWhenNameIsInvalid(string? name)
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var input = _fixture.GetExampleInput(name);
        
        var useCase = new UseCase.CreateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        var action = async () => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAnyAsync<EntityValidationException>(action);

        Assert.Equal($"Name should not be null or empty", exception.Message);      

    }
}
