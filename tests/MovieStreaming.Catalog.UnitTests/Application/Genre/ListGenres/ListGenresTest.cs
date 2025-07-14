using Moq;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
using MovieStreaming.Catalog.Application.UseCases.Genre.GetGenre;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.ListGenres;

[Collection(nameof(ListGenresTestFixture))]
public class ListGenresTest
{
    private readonly ListGenresTestFixture _fixture;

    public ListGenresTest(ListGenresTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(ListGenres))]
    [Trait("Application", "ListGenres - Use Cases")]
    public async Task ListGenres()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var input = _fixture.GetExampleInput();

        var genreListExample = _fixture.GetExampleGenresList();

        var outputRepositorySearch = new SearchOutput<DomainEntity.Genre>(
           currentPage: input.Page,
           perPage: input.PerPage,
           items: (IReadOnlyList<DomainEntity.Genre>)genreListExample,
           total: new Random().Next(50, 200)
        );

        genreRepositoryMock.Setup(x => x.Search(
            It.IsAny<SearchInput>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(outputRepositorySearch);

        var useCase = new UseCase
            .ListGenres(genreRepositoryMock.Object);

        ListGenresOutput output = await useCase.Handle(input, CancellationToken.None);

        Assert.NotNull(output);
        Assert.Equal(output.Page, outputRepositorySearch.CurrentPage);
        Assert.Equal(output.PerPage, outputRepositorySearch.PerPage);
        Assert.Equal(output.Total, outputRepositorySearch.Total);
        Assert.Equal(output.Items.Count, outputRepositorySearch.Items.Count);

        foreach (var expected in output.Items)
        {
            var actual = outputRepositorySearch.Items.FirstOrDefault(x => x.Id == expected.Id);

            Assert.NotNull(actual);
            Assert.Equal(expected.Id, actual!.Id);
            Assert.Equal(expected.Name, actual.Name);
            Assert.Equal(expected.IsActive, actual.IsActive);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
            Assert.Equal(expected.Categories.Count, actual.Categories.Count);

            foreach (var expectedId in actual.Categories)
                Assert.Contains(expectedId, expected.Categories);
        }

        genreRepositoryMock.Verify(
            x => x.Search(
                It.Is<SearchInput>(
                    searchInput => searchInput.Page == input.Page
                    && searchInput.PerPage == input.PerPage
                    && searchInput.Search == input.Search
                    && searchInput.OrderBy == input.Sort
                    && searchInput.Order == input.Dir
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [Fact(DisplayName = nameof(ListEmpty))]
    [Trait("Application", "ListGenres - Use Cases")]
    public async Task ListEmpty()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();
        var input = _fixture.GetExampleInput();

        var outputRepositorySearch = new SearchOutput<DomainEntity.Genre>(
           currentPage: input.Page,
           perPage: input.PerPage,
           items: new List<DomainEntity.Genre>(),
           total: new Random().Next(50, 200)
        );

        genreRepositoryMock.Setup(x => x.Search(
            It.IsAny<SearchInput>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(outputRepositorySearch);

        var useCase = new UseCase
            .ListGenres(genreRepositoryMock.Object);

        ListGenresOutput output = await useCase.Handle(input, CancellationToken.None);

        Assert.NotNull(output);
        Assert.Equal(output.Page, outputRepositorySearch.CurrentPage);
        Assert.Equal(output.PerPage, outputRepositorySearch.PerPage);
        Assert.Equal(output.Total, outputRepositorySearch.Total);
        Assert.Equal(output.Items.Count, outputRepositorySearch.Items.Count);

        genreRepositoryMock.Verify(
            x => x.Search(
                It.Is<SearchInput>(
                    searchInput => searchInput.Page == input.Page
                    && searchInput.PerPage == input.PerPage
                    && searchInput.Search == input.Search
                    && searchInput.OrderBy == input.Sort
                    && searchInput.Order == input.Dir
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }

    [Fact(DisplayName = nameof(ListUsingDefaultInputValues))]
    [Trait("Application", "ListGenres - Use Cases")]
    public async Task ListUsingDefaultInputValues()
    {
        var genreRepositoryMock = _fixture.GetGenreRepositoryMock();

        var genreListExample = _fixture.GetExampleGenresList();

        var outputRepositorySearch = new SearchOutput<DomainEntity.Genre>(
           currentPage: 1,
           perPage: 15,
           items: (IReadOnlyList<DomainEntity.Genre>)genreListExample,
           total: new Random().Next(50, 200)
        );

        genreRepositoryMock.Setup(x => x.Search(
            It.IsAny<SearchInput>(),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(outputRepositorySearch);

        var useCase = new UseCase
            .ListGenres(genreRepositoryMock.Object);

        ListGenresOutput output = await useCase.Handle(new ListGenresInput(), CancellationToken.None);
         
        genreRepositoryMock.Verify(
            x => x.Search(
                It.Is<SearchInput>(
                    searchInput => searchInput.Page == 1
                    && searchInput.PerPage == 15
                    && searchInput.Search == ""
                    && searchInput.OrderBy == ""
                    && searchInput.Order == ESearchOrder.Asc
                ),
                It.IsAny<CancellationToken>()
            ),
            Times.Once
        );
    }
}
