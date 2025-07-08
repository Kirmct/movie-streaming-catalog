using Moq;
using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
using MovieStreaming.Catalog.Application.UseCases.Genre.GetGenre;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Genre.GetGenre;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.GetGenre;

[Collection(nameof(GetGenreTestFixture))]
public class GetGenreTest
{
    private readonly GetGenreTestFixture _fixture;

    public GetGenreTest(GetGenreTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(GetGenre))]
    [Trait("Application", "GetGenre - Use Cases")]
    public async Task GetGenre()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();

        var exampleCategoriesIdList = _fixture.GetRandomIdsList();
        var exampleGenre = _fixture.GetExampleGenre(
            categoriesIds: exampleCategoriesIdList
        );

        genreRepositoryMock.Setup(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(exampleGenre);

        var input = new GetGenreInput(
            exampleGenre.Id
        );

        var useCase = new UseCase.GetGenre(
            genreRepositoryMock.Object
        );

        GenreModelOutput output = await useCase.Handle(input, CancellationToken.None);

        genreRepositoryMock.Verify(
            x => x.Get(
                It.Is<Guid>(x => x == exampleGenre.Id),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );

        Assert.NotNull(output);
        Assert.Equal(exampleGenre.Id, output.Id);
        Assert.Equal(exampleGenre.Name, output.Name);
        Assert.Equal(exampleGenre.IsActive, output.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, output.CreatedAt);
        Assert.Equal(exampleGenre.Categories.Count, output.Categories.Count);

        foreach (var item in exampleGenre.Categories)
            Assert.Contains(item, output.Categories);
    }

    [Fact(DisplayName = nameof(ThrowWhenNotFound))]
    [Trait("Application", "GetGenre - Use Cases")]
    public async Task ThrowWhenNotFound()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();

        var exampleId = Guid.NewGuid();

        genreRepositoryMock.Setup(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()
        )).ThrowsAsync(new NotFoundException($"Genre '{exampleId}' not found."));

        var input = new GetGenreInput(
            exampleId
        );

        var useCase = new UseCase.GetGenre(
            genreRepositoryMock.Object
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
