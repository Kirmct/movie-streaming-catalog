using Moq;
using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Application.UseCases.Genre.DeleteGenre;
using MovieStreaming.Catalog.Application.UseCases.Genre.GetGenre;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Genre.DeleteGenre;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.DeleteGenre;

[Collection(nameof(DeleteGenreTestFixture))]
public class DeleteGenreTest
{
    private readonly DeleteGenreTestFixture _fixture;

    public DeleteGenreTest(DeleteGenreTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(DeleteGenre))]
    [Trait("Application", "DeleteGenre - Use Cases")]
    public async Task DeleteGenre()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var unitOfWorkMock = _fixture.GetUnitOfWorkMock();

        var exampleGenre = _fixture.GetExampleGenre(
            categoriesIds: _fixture.GetRandomIdsList()
        );

        genreRepositoryMock.Setup(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        var input = new DeleteGenreInput(
            exampleGenre.Id
        );

        var useCase = new UseCase.DeleteGenre(
            genreRepositoryMock.Object,
            unitOfWorkMock.Object
        );

        await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Get(
                It.Is<Guid>(x => x == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        genreRepositoryMock.Verify(
            x => x.Get(
                It.Is<Guid>(x => x == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        genreRepositoryMock.Verify(x => x.Delete(
           exampleGenre,
           It.IsAny<CancellationToken>()
       ), Times.Once);

        unitOfWorkMock.Verify(x => x.Commit(
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact(DisplayName = nameof(DeleteThrowWhenNotFound))]
    [Trait("Application", "DeleteGenre - Use Cases")]
    public async Task DeleteThrowWhenNotFound()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();

        var exampleId = Guid.NewGuid();

        genreRepositoryMock.Setup(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()
        )).ThrowsAsync(new NotFoundException($"Genre '{exampleId}' not found."));

        var input = new DeleteGenreInput(
            exampleId
        );

        var useCase = new UseCase.DeleteGenre(
            genreRepositoryMock.Object,
            _fixture.GetUnitOfWorkMock().Object
        );

        var action = async () => await useCase.Handle(input, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<NotFoundException>(action);

        genreRepositoryMock.Verify(
            x => x.Get(
                It.Is<Guid>(x => x == exampleId),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.Equal($"Genre '{exampleId}' not found.", exception.Message);
    }
}
