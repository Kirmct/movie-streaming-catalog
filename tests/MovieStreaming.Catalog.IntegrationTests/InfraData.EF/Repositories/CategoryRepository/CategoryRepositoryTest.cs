using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.Infra.Data.EF;
using Repository = MovieStreaming.Catalog.Infra.Data.EF.Repositories;

namespace MovieStreaming.Catalog.IntegrationTests.InfraData.EF.Repositories.CategoryRepository;

[Collection(nameof(CategoryRepositoryTestFixture))]
public class CategoryRepositoryTest
{
    private readonly CategoryRepositoryTestFixture _fixture;

    public CategoryRepositoryTest(CategoryRepositoryTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact(DisplayName = nameof(Insert))]
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
    public async Task Insert()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategory = _fixture.GetExampleCategory();

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        await categoryRepository.Insert(exampleCategory, CancellationToken.None);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(exampleCategory.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(exampleCategory.Name, dbCategory!.Name);
        Assert.Equal(exampleCategory.Description, dbCategory!.Description);
        Assert.Equal(exampleCategory.IsActive, dbCategory!.IsActive);
        Assert.Equal(exampleCategory.CreatedAt, dbCategory.CreatedAt);
    }

    [Fact(DisplayName = nameof(Get))]
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
    public async Task Get()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategory = _fixture.GetExampleCategory();
        var exampleCategoryList = _fixture.GetExampleCategoryList(15);
        exampleCategoryList.Add(exampleCategory);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new Repository.CategoryRepository(_fixture.CreateDbContext(true));

        var dbCategory = await categoryRepository.Get(exampleCategory.Id, CancellationToken.None);

        Assert.NotNull(dbCategory);
        Assert.Equal(exampleCategory.Id, dbCategory!.Id);
        Assert.Equal(exampleCategory.Name, dbCategory!.Name);
        Assert.Equal(exampleCategory.Description, dbCategory!.Description);
        Assert.Equal(exampleCategory.IsActive, dbCategory!.IsActive);
        Assert.Equal(exampleCategory.CreatedAt, dbCategory.CreatedAt);
    }

    [Fact(DisplayName = nameof(GetThrowIfNotFound))]
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
    public async Task GetThrowIfNotFound()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();
        var exampleId = Guid.NewGuid();
        var exampleCategoryList = _fixture.GetExampleCategoryList(15);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        Func<Task> task = async () => await categoryRepository.Get(exampleId, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<NotFoundException>(task);
        Assert.Equal($"Category '{exampleId}' not found.", exception.Message);
    }

    [Fact(DisplayName = nameof(Update))]
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
    public async Task Update()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategory = _fixture.GetExampleCategory();
        var newCategoryValues = _fixture.GetExampleCategory();

        var exampleCategoryList = _fixture.GetExampleCategoryList(15);
        exampleCategoryList.Add(exampleCategory);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        exampleCategory.Update(newCategoryValues.Name, newCategoryValues.Description);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        await categoryRepository.Update(exampleCategory, CancellationToken.None);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(exampleCategory.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(exampleCategory.Id, dbCategory!.Id);
        Assert.Equal(exampleCategory.Name, dbCategory!.Name);
        Assert.Equal(exampleCategory.Description, dbCategory!.Description);
        Assert.Equal(exampleCategory.IsActive, dbCategory!.IsActive);
        Assert.Equal(exampleCategory.CreatedAt, dbCategory.CreatedAt);
    }

    [Fact(DisplayName = nameof(Delete))]
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
    public async Task Delete()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategory = _fixture.GetExampleCategory();

        var exampleCategoryList = _fixture.GetExampleCategoryList(15);
        exampleCategoryList.Add(exampleCategory);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        await categoryRepository.Delete(exampleCategory, CancellationToken.None);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var dbCategory = await _fixture.CreateDbContext(true).Categories.FindAsync(exampleCategory.Id);

        Assert.Null(dbCategory);
    }

    [Fact(DisplayName = nameof(SearchReturnListAndTotal))]
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
    public async Task SearchReturnListAndTotal()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var exampleCategoryList = _fixture.GetExampleCategoryList(15);

        await dbContext.AddRangeAsync(exampleCategoryList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        var searchInput = new SearchInput(1, 20, "", "", ESearchOrder.Desc);

        var output = await categoryRepository.Search(searchInput, CancellationToken.None);
        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.CurrentPage);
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
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
    public async Task SearchReturnEmpty()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        var searchInput = new SearchInput(1, 20, "", "", ESearchOrder.Desc);

        var output = await categoryRepository.Search(searchInput, CancellationToken.None);

        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.CurrentPage);
        Assert.Equal(searchInput.PerPage, output.PerPage);
        Assert.Equal(0, output.Total);
        Assert.Equal(0, output.Items.Count);
    }

    [Theory(DisplayName = nameof(SearchReturnPaginated))]
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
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

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        var searchInput = new SearchInput(page, perPage, "", "", ESearchOrder.Desc);

        var output = await categoryRepository.Search(searchInput, CancellationToken.None);
        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.CurrentPage);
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
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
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

        var categoryRepository = new Repository.CategoryRepository(dbContext);

        var searchInput = new SearchInput(page, perPage, search, "", ESearchOrder.Desc);

        var output = await categoryRepository.Search(searchInput, CancellationToken.None);
        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.CurrentPage);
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
    [Trait("Integration/Infra.Data", "CategoryRepository - Repositories")]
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

        var categoryRepository = new Repository.CategoryRepository(dbContext);
        var searchOrder = order.ToLower() == "asc" ? ESearchOrder.Asc : ESearchOrder.Desc;
        var searchInput = new SearchInput(1, 20, "", orderBy, searchOrder);

        var output = await categoryRepository.Search(searchInput, CancellationToken.None);

        var expectedOrderedList = _fixture.CloneCategoriesListOrdered(
            exampleCategoryList, 
            orderBy, 
            searchOrder
        );

        Assert.NotNull(output);
        Assert.NotNull(output.Items);
        Assert.Equal(searchInput.Page, output.CurrentPage);
        Assert.Equal(searchInput.PerPage, output.PerPage);
        Assert.Equal(exampleCategoryList.Count, output.Total);
        Assert.Equal(exampleCategoryList.Count, output.Items.Count);

        for ( int i = 0; i < expectedOrderedList.Count; i++)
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
