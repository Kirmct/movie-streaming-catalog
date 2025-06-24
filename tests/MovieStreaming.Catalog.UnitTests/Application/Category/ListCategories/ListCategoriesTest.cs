using Moq;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Category.ListCategories;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.UnitTests.Application.Category.ListCategories;
[Collection(nameof(ListCategoriesTestFixture))]
public class ListCategoriesTest
{
    private readonly ListCategoriesTestFixture _fixture;

    public ListCategoriesTest(ListCategoriesTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact(DisplayName = nameof(List))]
    [Trait("Application", "ListCategories - Use Cases")]
    public async Task List()
    {
        var categoriesList = _fixture.GetExampleCategoriesList();
        var respositoryeMock = _fixture.GetRepositoryMock();

        var input = _fixture.GetExampleInput();

        var outputRepositorySearch = new SearchOutput<DomainEntity.Category>(
           currentPage: input.Page,
           perPage: input.PerPage,
           items: (IReadOnlyList<DomainEntity.Category>)categoriesList,
           total: new Random().Next(50, 200)
        );

        respositoryeMock.Setup(x => x.Search(
            It.Is<SearchInput>(
                searchInput => searchInput.Page == input.Page
                && searchInput.PerPage == input.PerPage
                && searchInput.Search == input.Search
                && searchInput.OrderBy == input.Sort
                && searchInput.Order == input.Dir
            ),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(outputRepositorySearch);

        var useCase = new UseCase.ListCategories(respositoryeMock.Object);

        var output = await useCase.Handle(input, CancellationToken.None);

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
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.IsActive, actual.IsActive);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        respositoryeMock.Verify(x => x.Search(
                It.Is<SearchInput>(
                    searchInput => searchInput.Page == input.Page
                    && searchInput.PerPage == input.PerPage
                    && searchInput.Search == input.Search
                    && searchInput.OrderBy == input.Sort
                    && searchInput.Order == input.Dir
            ),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Theory(DisplayName = nameof(ListInputWithoutAllParameters))]
    [Trait("Application", "ListCategories - Use Cases")]
    [MemberData(
        nameof(ListCategoriesTestDataGenerator.GetInputsWithoutAllParameters),
        parameters: 14,
        MemberType = typeof(ListCategoriesTestDataGenerator)
    )]
    public async Task ListInputWithoutAllParameters(UseCase.ListCategoriesInput input)
    {
        var categoriesList = _fixture.GetExampleCategoriesList();
        var respositoryeMock = _fixture.GetRepositoryMock();


        var outputRepositorySearch = new SearchOutput<DomainEntity.Category>(
           currentPage: input.Page,
           perPage: input.PerPage,
           items: (IReadOnlyList<DomainEntity.Category>)categoriesList,
           total: new Random().Next(50, 200)
        );

        respositoryeMock.Setup(x => x.Search(
            It.Is<SearchInput>(
                searchInput => searchInput.Page == input.Page
                && searchInput.PerPage == input.PerPage
                && searchInput.Search == input.Search
                && searchInput.OrderBy == input.Sort
                && searchInput.Order == input.Dir
            ),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(outputRepositorySearch);

        var useCase = new UseCase.ListCategories(respositoryeMock.Object);

        var output = await useCase.Handle(input, CancellationToken.None);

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
            Assert.Equal(expected.Description, actual.Description);
            Assert.Equal(expected.IsActive, actual.IsActive);
            Assert.Equal(expected.CreatedAt, actual.CreatedAt);
        }

        respositoryeMock.Verify(x => x.Search(
                It.Is<SearchInput>(
                    searchInput => searchInput.Page == input.Page
                    && searchInput.PerPage == input.PerPage
                    && searchInput.Search == input.Search
                    && searchInput.OrderBy == input.Sort
                    && searchInput.Order == input.Dir
            ),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }

    [Fact(DisplayName = nameof(ListOkWhenEmpty))]
    [Trait("Application", "ListCategories - Use Cases")]
    public async Task ListOkWhenEmpty()
    {
        var categoriesList = _fixture.GetExampleCategoriesList();
        var respositoryeMock = _fixture.GetRepositoryMock();

        var input = _fixture.GetExampleInput();

        var outputRepositorySearch = new SearchOutput<DomainEntity.Category>(
           currentPage: input.Page,
           perPage: input.PerPage,
           items: new List<DomainEntity.Category>().AsReadOnly(),
           total: 0
        );

        respositoryeMock.Setup(x => x.Search(
            It.Is<SearchInput>(
                searchInput => searchInput.Page == input.Page
                && searchInput.PerPage == input.PerPage
                && searchInput.Search == input.Search
                && searchInput.OrderBy == input.Sort
                && searchInput.Order == input.Dir
            ),
            It.IsAny<CancellationToken>()
        )).ReturnsAsync(outputRepositorySearch);

        var useCase = new UseCase.ListCategories(respositoryeMock.Object);

        var output = await useCase.Handle(input, CancellationToken.None);

        Assert.NotNull(output);
        Assert.Equal(output.Page, outputRepositorySearch.CurrentPage);
        Assert.Equal(output.PerPage, outputRepositorySearch.PerPage);
        Assert.Equal(0, output.Total);
        Assert.Equal(0, output.Items.Count);

        respositoryeMock.Verify(x => x.Search(
                It.Is<SearchInput>(
                    searchInput => searchInput.Page == input.Page
                    && searchInput.PerPage == input.PerPage
                    && searchInput.Search == input.Search
                    && searchInput.OrderBy == input.Sort
                    && searchInput.Order == input.Dir
            ),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }
}
