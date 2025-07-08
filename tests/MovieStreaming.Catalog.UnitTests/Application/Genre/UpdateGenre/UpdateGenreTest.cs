using Moq;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Genre.UpdateGenre;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Application.UseCases.Genre.UpdateGenre;
using MovieStreaming.Catalog.Application.Exceptions;
using FluentAssertions;
using MovieStreaming.Catalog.Domain.Exceptions;
namespace MovieStreaming.Catalog.UnitTests.Application.Genre.UpdateGenre;

[Collection(nameof(UpdateGenreTestFixture))]
public class UpdateGenreTest
{
    private readonly UpdateGenreTestFixture _fixture;

    public UpdateGenreTest(UpdateGenreTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact(DisplayName = nameof(UpdateGenre))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    public async Task UpdateGenre()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var exampleGenre = _fixture.GetExampleGenre();
        var newNameExample = _fixture.GetValidGenreName();
        var newIsActive = !exampleGenre.IsActive;

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            newNameExample,
            newIsActive
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            _fixture.GetCategoryRepositoryMock().Object
        );

        GenreModelOutput output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Update(
                It.Is<DomainEntity.Genre>(x => x.Id == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            x => x.Commit(
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.Equal(exampleGenre.Id, output.Id);
        Assert.Equal(newNameExample, output.Name);
        Assert.Equal(newIsActive, output.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, output.CreatedAt);
        Assert.Equal(0, output.Categories.Count);
    }

    [Fact(DisplayName = nameof(ThrowWhenNotFound))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    public async Task ThrowWhenNotFound()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var exampleId = Guid.NewGuid();
        var newNameExample = _fixture.GetValidGenreName();

        genreRepositoryMock.Setup(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()
        )).ThrowsAsync(new NotFoundException($"Genre '{exampleId}' not found."));

        var input = new UpdateGenreInput(
            Guid.NewGuid(),
            newNameExample,
            true
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            _fixture.GetCategoryRepositoryMock().Object
        );

        var action = async () => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<NotFoundException>(action);
        Assert.Equal($"Genre '{exampleId}' not found.", exception.Message);
    }

    [Theory(DisplayName = nameof(ThrowWhenNameIsInvalid))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task ThrowWhenNameIsInvalid(string name)
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var exampleGenre = _fixture.GetExampleGenre();

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            name,
            true
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            _fixture.GetCategoryRepositoryMock().Object
        );

        var action = async () => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<EntityValidationException>(action);
        Assert.Equal($"Name should not be null or empty", exception.Message);
    }

    [Theory(DisplayName = nameof(UpdateGenreOnlyName))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    [InlineData(true)]
    [InlineData(false)]
    public async Task UpdateGenreOnlyName(bool isActive)
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var exampleGenre = _fixture.GetExampleGenre(isActive: isActive);
        var newNameExample = _fixture.GetValidGenreName();

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            newNameExample
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            _fixture.GetCategoryRepositoryMock().Object
        );

        GenreModelOutput output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Update(
                It.Is<DomainEntity.Genre>(x => x.Id == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            x => x.Commit(
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.Equal(exampleGenre.Id, output.Id);
        Assert.Equal(newNameExample, output.Name);
        Assert.Equal(isActive, output.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, output.CreatedAt);
        Assert.Equal(0, output.Categories.Count);
    }

    [Fact(DisplayName = nameof(UpdateGenreAddingCategoriesIds))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    public async Task UpdateGenreAddingCategoriesIds()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var exampleGenre = _fixture.GetExampleGenre();
        var newNameExample = _fixture.GetValidGenreName();
        var newIsActive = !exampleGenre.IsActive;
        var exampleCategoriesIdList = _fixture.GetRandomIdsList();

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        categoryRepositoryMock.Setup(x => x.GetIdsListByIds(
           It.IsAny<List<Guid>>(),
           It.IsAny<CancellationToken>()
       )).ReturnsAsync(exampleCategoriesIdList);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            newNameExample,
            newIsActive,
            exampleCategoriesIdList
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        GenreModelOutput output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Update(
                It.Is<DomainEntity.Genre>(x => x.Id == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            x => x.Commit(
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.Equal(exampleGenre.Id, output.Id);
        Assert.Equal(newNameExample, output.Name);
        Assert.Equal(newIsActive, output.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, output.CreatedAt);
        Assert.Equal(exampleCategoriesIdList.Count, output.Categories.Count);

        foreach (var item in exampleCategoriesIdList)
            Assert.Contains(item, output.Categories);
    }

    [Fact(DisplayName = nameof(UpdateGenreReplacingCategoriesIds))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    public async Task UpdateGenreReplacingCategoriesIds()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();

        var exampleGenre = _fixture.GetExampleGenre(
            categoriesIds: _fixture.GetRandomIdsList()
        );
        var newNameExample = _fixture.GetValidGenreName();
        var newIsActive = !exampleGenre.IsActive;
        var exampleCategoriesIdList = _fixture.GetRandomIdsList();

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        categoryRepositoryMock.Setup(x => x.GetIdsListByIds(
           It.IsAny<List<Guid>>(),
           It.IsAny<CancellationToken>()
       )).ReturnsAsync(exampleCategoriesIdList);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            newNameExample,
            newIsActive,
            exampleCategoriesIdList
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        GenreModelOutput output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Update(
                It.Is<DomainEntity.Genre>(x => x.Id == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            x => x.Commit(
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.Equal(exampleGenre.Id, output.Id);
        Assert.Equal(newNameExample, output.Name);
        Assert.Equal(newIsActive, output.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, output.CreatedAt);
        Assert.Equal(exampleCategoriesIdList.Count, output.Categories.Count);

        foreach (var item in exampleCategoriesIdList)
            Assert.Contains(item, output.Categories);
    }

    [Fact(DisplayName = nameof(ThrowWhenCategoryNotFound))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    public async Task ThrowWhenCategoryNotFound()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var exampleGenre = _fixture.GetExampleGenre(
            categoriesIds: _fixture.GetRandomIdsList()
        );

        var exampleNewCategoriesIdsList = _fixture.GetRandomIdsList(10);
        var listReturnedByCategoryRepository =
            exampleNewCategoriesIdsList
                .GetRange(0, exampleNewCategoriesIdsList.Count - 2);

        var idsNotReturnedByCategoryRepository =
            exampleNewCategoriesIdsList
                .GetRange(exampleNewCategoriesIdsList.Count - 2, 2);

        var newNameExample = _fixture.GetValidGenreName();
        var newIsActive = !exampleGenre.IsActive;

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        categoryRepositoryMock.Setup(x => x.GetIdsListByIds(
            It.IsAny<List<Guid>>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(listReturnedByCategoryRepository);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            newNameExample,
            newIsActive,
            exampleNewCategoriesIdsList
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        var action = async () => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<RelatedAggregateException>(action);

        var notFoundIdsAsString = string
            .Join(", ", idsNotReturnedByCategoryRepository
        );
        Assert.Equal($"Related category Id (or Ids) not found: {notFoundIdsAsString}", exception.Message);

    }

    [Fact(DisplayName = nameof(UpdateGenreWithoutCategoriesIds))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    public async Task UpdateGenreWithoutCategoriesIds()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();

        var exampleCategoriesIdList = _fixture.GetRandomIdsList();
        var exampleGenre = _fixture.GetExampleGenre(
            categoriesIds: exampleCategoriesIdList
        );
        var newNameExample = _fixture.GetValidGenreName();
        var newIsActive = !exampleGenre.IsActive;

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            newNameExample,
            newIsActive
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        GenreModelOutput output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Update(
                It.Is<DomainEntity.Genre>(x => x.Id == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            x => x.Commit(
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.Equal(exampleGenre.Id, output.Id);
        Assert.Equal(newNameExample, output.Name);
        Assert.Equal(newIsActive, output.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, output.CreatedAt);
        Assert.Equal(exampleCategoriesIdList.Count, output.Categories.Count);

        foreach (var item in exampleCategoriesIdList)
            Assert.Contains(item, output.Categories);
    }

    [Fact(DisplayName = nameof(UpdateGenreWithEmptyCategoriesIdsList))]
    [Trait("Application", "UpdateGenre - Use Cases")]
    public async Task UpdateGenreWithEmptyCategoriesIdsList()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();
        var categoryRepositoryMock = _fixture.GetCategoryRepositoryMock();

        var exampleCategoriesIdList = _fixture.GetRandomIdsList();
        var exampleGenre = _fixture.GetExampleGenre(
            categoriesIds: exampleCategoriesIdList
        );
        var newNameExample = _fixture.GetValidGenreName();
        var newIsActive = !exampleGenre.IsActive;

        genreRepositoryMock.Setup(x => x.Get(
            It.Is<Guid>(x => x == exampleGenre.Id),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        var input = new UpdateGenreInput(
            exampleGenre.Id,
            newNameExample,
            newIsActive,
            new List<Guid>()
        );

        var useCase = new UseCase.UpdateGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object,
            categoryRepositoryMock.Object
        );

        GenreModelOutput output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Update(
                It.Is<DomainEntity.Genre>(x => x.Id == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        unitOfWorkMock.Verify(
            x => x.Commit(
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.Equal(exampleGenre.Id, output.Id);
        Assert.Equal(newNameExample, output.Name);
        Assert.Equal(newIsActive, output.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, output.CreatedAt);
        Assert.Equal(0, output.Categories.Count);
    }
}
