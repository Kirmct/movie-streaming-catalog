using MovieStreaming.Catalog.Application.UseCases.Category.ListCategories;
using MovieStreaming.Catalog.Domain.SeedWork;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.Infra.Data.EF;
using MovieStreaming.Catalog.Infra.Data.EF.Repositories;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Category.ListCategories;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.ListCategories;

[Collection(nameof(ListCategoriesTestFixture))]
public class ListCategoriesTest
{
    private readonly ListCategoriesTestFixture _fixture;

    public ListCategoriesTest(ListCategoriesTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(SearchReturnListAndTotal))]
    [Trait("Integration/Application", "LisCategories - UseCases")]
    public async Task SearchReturnListAndTotal()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategoryList = _fixture.GetExampleCategoryList(15);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new CategoryRepository(dbContext);

        var searchInput = new ListCategoriesInput(1, 20);

        var useCase = new UseCase.ListCategories(categoryRepository);

        var output = await useCase.Handle(searchInput, CancellationToken.None);

        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.Page);
        Assert.Equal(searchInput.PerPage, output.PerPage);
        Assert.Equal(exampleCategoryList.Count, output.Total);
        Assert.Equal(exampleCategoryList.Count, output.Items.Count);

        foreach (var item in output.Items)
        {
            var exampleItem = exampleCategoryList.Find(c => c.Id == item.Id);

            Assert.NotNull(exampleItem);
            Assert.Equal(exampleItem!.Name, item!.Name);
            Assert.Equal(exampleItem.Description, item!.Description);
            Assert.Equal(exampleItem.IsActive, item!.IsActive);
            Assert.Equal(exampleItem.CreatedAt, item.CreatedAt);
        }
    }

    [Fact(DisplayName = nameof(SearchReturnEmpty))]
    [Trait("Integration/Application", "LisCategories - UseCases")]
    public async Task SearchReturnEmpty()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoryRepository = new CategoryRepository(dbContext);

        var searchInput = new ListCategoriesInput(1, 20);

        var useCase = new UseCase.ListCategories(categoryRepository);

        var output = await useCase.Handle(searchInput, CancellationToken.None);

        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.Page);
        Assert.Equal(searchInput.PerPage, output.PerPage);
        Assert.Equal(0, output.Total);
        Assert.Equal(0, output.Items.Count);
    }

    [Theory(DisplayName = nameof(SearchReturnPaginated))]
    [Trait("Integration/Application", "LisCategories - UseCases")]
    [InlineData(10, 1, 5, 5)]
    [InlineData(10, 2, 5, 5)]
    [InlineData(7, 2, 5, 2)]
    [InlineData(7, 3, 5, 0)]
    public async Task SearchReturnPaginated(
        int quantityCategoriesToGenerate,
        int page,
        int perPage,
        int expectedQuantityItems
    )
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategoryList = _fixture.GetExampleCategoryList(quantityCategoriesToGenerate);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new CategoryRepository(dbContext);

        var searchInput = new ListCategoriesInput(page, perPage);

        var useCase = new UseCase.ListCategories(categoryRepository);

        var output = await useCase.Handle(searchInput, CancellationToken.None);
        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.Page);
        Assert.Equal(searchInput.PerPage, output.PerPage);
        Assert.Equal(quantityCategoriesToGenerate, output.Total);
        Assert.Equal(expectedQuantityItems, output.Items.Count);

        foreach (var item in output.Items)
        {
            var exampleItem = exampleCategoryList.Find(c => c.Id == item.Id);

            Assert.NotNull(exampleItem);
            Assert.Equal(exampleItem!.Name, item!.Name);
            Assert.Equal(exampleItem.Description, item!.Description);
            Assert.Equal(exampleItem.IsActive, item!.IsActive);
            Assert.Equal(exampleItem.CreatedAt, item.CreatedAt);
        }
    }


    [Theory(DisplayName = nameof(SearchReturnPaginated))]
    [Trait("Integration/Application", "LisCategories - UseCases")]
    [InlineData("Action", 1, 5, 1, 1)]
    [InlineData("Horror", 1, 5, 3, 3)]
    [InlineData("Horror", 2, 5, 0, 3)]
    [InlineData("Sci-fi", 1, 5, 4, 4)]
    [InlineData("Sci-fi", 1, 2, 2, 4)]
    [InlineData("Sci-fi", 2, 3, 1, 4)]
    [InlineData("Comedy", 1, 5, 0, 0)]
    [InlineData("Robots", 1, 5, 2, 2)]
    public async Task SearchByText(
        string search,
        int page,
        int perPage,
        int expectedQuantityItemsReturned,
        int expectedQuantityTotalItems
    )
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategoryList = _fixture.GetExampleCategoryListWithNames(new List<string>()
        {
            "Action",
            "Horror",
            "Horror - Robots",
            "Horror - Based on Real Facts",
            "Drama",
            "Sci-fi IA",
            "Sci-fi Space",
            "Sci-fi Robots",
            "Sci-fi Future",
        });

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new CategoryRepository(dbContext);

        var searchInput = new ListCategoriesInput(page, perPage, search, "", ESearchOrder.Desc);

        var useCase = new UseCase.ListCategories(categoryRepository);

        var output = await useCase.Handle(searchInput, CancellationToken.None);
        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.Page);
        Assert.Equal(searchInput.PerPage, output.PerPage);
        Assert.Equal(expectedQuantityTotalItems, output.Total);
        Assert.Equal(expectedQuantityItemsReturned, output.Items.Count);

        foreach (var item in output.Items)
        {
            var exampleItem = exampleCategoryList.Find(c => c.Id == item.Id);

            Assert.NotNull(exampleItem);
            Assert.Equal(exampleItem!.Name, item!.Name);
            Assert.Equal(exampleItem.Description, item!.Description);
            Assert.Equal(exampleItem.IsActive, item!.IsActive);
            Assert.Equal(exampleItem.CreatedAt, item.CreatedAt);
        }
    }

    [Theory(DisplayName = nameof(SearchReturnPaginated))]
    [Trait("Integration/Application", "LisCategories - UseCases")]
    [InlineData("name", "asc")]
    [InlineData("name", "desc")]
    [InlineData("id", "asc")]
    [InlineData("id", "desc")]
    [InlineData("createdat", "asc")]
    [InlineData("createdat", "desc")]
    [InlineData("", "desc")]
    public async Task SearchByOrder(
        string orderBy,
        string order
    )
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategoryList = _fixture.GetExampleCategoryList(10);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new CategoryRepository(dbContext);
        var searchOrder = order.ToLower() == "asc" ? ESearchOrder.Asc : ESearchOrder.Desc;
        var searchInput = new ListCategoriesInput(1, 20, "", orderBy, searchOrder);

        var useCase = new UseCase.ListCategories(categoryRepository);

        var output = await useCase.Handle(searchInput, CancellationToken.None);

        var expectedOrderedList = _fixture.CloneCategoriesListOrdered(
            exampleCategoryList,
            orderBy,
            searchOrder
        );

        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.Page);
        Assert.Equal(searchInput.PerPage, output.PerPage);
        Assert.Equal(exampleCategoryList.Count, output.Total);
        Assert.Equal(exampleCategoryList.Count, output.Items.Count);

        for (int i = 0; i < expectedOrderedList.Count; i++)
        {
            var expectedItem = expectedOrderedList[i];
            var outputItem = output.Items[i];

            Assert.NotNull(expectedItem);
            Assert.Equal(expectedItem.Id, outputItem.Id);
            Assert.Equal(expectedItem.Name, outputItem.Name);
            Assert.Equal(expectedItem.Description, outputItem.Description);
            Assert.Equal(expectedItem.IsActive, outputItem.IsActive);
            Assert.Equal(expectedItem.CreatedAt, outputItem.CreatedAt);
        }

    }
}
