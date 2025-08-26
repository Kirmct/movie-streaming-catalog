using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.Infra.Data.EF;
using MovieStreaming.Catalog.Infra.Data.EF.Models;
using Repository = MovieStreaming.Catalog.Infra.Data.EF.Repositories;


namespace MovieStreaming.Catalog.IntegrationTests.InfraData.EF.Repositories.GenreRepository;

[Collection(nameof(GenreRepositoryTestFixture))]
public class GenreRepositoryTest
{
    private readonly GenreRepositoryTestFixture _fixture;

    public GenreRepositoryTest(GenreRepositoryTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(Insert))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task Insert()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoriesListExample = _fixture.GetExampleCategoryList(3);
        await dbContext.Categories.AddRangeAsync(categoriesListExample);
        await dbContext.SaveChangesAsync();

        var exampleGenre = _fixture
            .GetExampleGenre(categoriesIds: categoriesListExample.Select(x => x.Id).ToList());

        var genreRepository = new Repository.GenreRepository(dbContext);

        await genreRepository.Insert(exampleGenre, CancellationToken.None);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var assertDbContext = _fixture.CreateDbContext(true);

        var dbGenre = await assertDbContext
            .Genres.FindAsync(exampleGenre.Id);

        Assert.NotNull(dbGenre);
        Assert.Equal(exampleGenre.Name, dbGenre!.Name);
        Assert.Equal(exampleGenre.IsActive, dbGenre!.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, dbGenre.CreatedAt);

        var genreCategoriesRelations = await assertDbContext
            .GenresCategories.Where(r => r.GenreId == exampleGenre.Id)
            .ToListAsync();

        Assert.Equal(categoriesListExample.Count, genreCategoriesRelations.Count);

        foreach (var relation in genreCategoriesRelations)
        {
            var expected = categoriesListExample
                .FirstOrDefault(x => x.Id == relation.CategoryId);
            Assert.NotNull(expected);
        }
    }

    [Fact(DisplayName = nameof(Get))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task Get()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoriesListExample = _fixture.GetExampleCategoryList(3);
        await dbContext.Categories.AddRangeAsync(categoriesListExample);

        var exampleGenre = _fixture
            .GetExampleGenre(categoriesIds: categoriesListExample.Select(x => x.Id).ToList());

        await dbContext.Genres.AddAsync(exampleGenre);

        foreach (var categoryId in exampleGenre.Categories)
        {
            var relation = new GenresCategories(categoryId, exampleGenre.Id);
            await dbContext.GenresCategories.AddAsync(relation);
        }
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var genreRepository = new Repository.GenreRepository(_fixture.CreateDbContext(true));

        var genreFromRepository = await genreRepository
            .Get(exampleGenre.Id, CancellationToken.None);

        Assert.NotNull(genreFromRepository);
        Assert.Equal(exampleGenre.Name, genreFromRepository!.Name);
        Assert.Equal(exampleGenre.IsActive, genreFromRepository!.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, genreFromRepository.CreatedAt);

        Assert.Equal(exampleGenre.Categories.Count, genreFromRepository.Categories.Count);

        foreach (var categoryId in genreFromRepository.Categories)
        {
            var expected = categoriesListExample
                .FirstOrDefault(x => x.Id == categoryId);
            Assert.NotNull(expected);
        }
    }

    [Fact(DisplayName = nameof(GetThrowErrorWhenNotFound))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task GetThrowErrorWhenNotFound()
    {
        var exampleGuid = Guid.NewGuid();
        AppDbContext dbContext = _fixture.CreateDbContext();
        var categoriesListExample = _fixture.GetExampleCategoryList(3);
        await dbContext.Categories.AddRangeAsync(categoriesListExample);

        var exampleGenre = _fixture
            .GetExampleGenre(categoriesIds: categoriesListExample.Select(x => x.Id).ToList());

        await dbContext.Genres.AddAsync(exampleGenre);

        foreach (var categoryId in exampleGenre.Categories)
        {
            var relation = new GenresCategories(categoryId, exampleGenre.Id);
            await dbContext.GenresCategories.AddAsync(relation);
        }
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var genreRepository = new Repository.GenreRepository(_fixture.CreateDbContext(true));

        var action = async () => await genreRepository
            .Get(exampleGuid, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<NotFoundException>(action);
        Assert.Equal($"Genre '{exampleGuid}' not found.", exception.Message);
    }

    [Fact(DisplayName = nameof(Delete))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task Delete()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoriesListExample = _fixture.GetExampleCategoryList(3);
        await dbContext.Categories.AddRangeAsync(categoriesListExample);

        var exampleGenre = _fixture
            .GetExampleGenre(categoriesIds: categoriesListExample.Select(x => x.Id).ToList());

        await dbContext.Genres.AddAsync(exampleGenre);

        foreach (var categoryId in exampleGenre.Categories)
        {
            var relation = new GenresCategories(categoryId, exampleGenre.Id);
            await dbContext.GenresCategories.AddAsync(relation);
        }
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var repositoryDbContext = _fixture.CreateDbContext(true);
        var genreRepository = new Repository.GenreRepository(repositoryDbContext);

        await genreRepository.Delete(exampleGenre, CancellationToken.None);
        await repositoryDbContext.SaveChangesAsync(CancellationToken.None);

        var assertDbContext = _fixture.CreateDbContext(true);

        var dbGenre = await assertDbContext
            .Genres.FindAsync(exampleGenre.Id);
        Assert.Null(dbGenre);

        var categoriesIdsList = await assertDbContext.GenresCategories
            .AsNoTracking().Where(x => x.GenreId == exampleGenre.Id)
            .Select(x => x.CategoryId)
            .ToListAsync();

        Assert.Empty(categoriesIdsList);
        Assert.NotNull(categoriesIdsList);
    }

    [Fact(DisplayName = nameof(Update))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task Update()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoriesListExample = _fixture.GetExampleCategoryList(3);
        await dbContext.Categories.AddRangeAsync(categoriesListExample);

        var exampleGenre = _fixture
            .GetExampleGenre(categoriesIds: categoriesListExample.Select(x => x.Id).ToList());

        await dbContext.Genres.AddAsync(exampleGenre);

        foreach (var categoryId in exampleGenre.Categories)
        {
            var relation = new GenresCategories(categoryId, exampleGenre.Id);
            await dbContext.GenresCategories.AddAsync(relation);
        }
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var actDbContext = _fixture.CreateDbContext(true);

        var genreRepository = new Repository.GenreRepository(actDbContext);

        exampleGenre.Update(_fixture.GetValidGenreName());
        if (exampleGenre.IsActive)
            exampleGenre.Deactivate();
        else
            exampleGenre.Activate();

        await genreRepository
            .Update(exampleGenre, CancellationToken.None);
        await actDbContext.SaveChangesAsync(CancellationToken.None);

        var assertDbContext = _fixture.CreateDbContext(true);

        var dbGenre = await assertDbContext
            .Genres.FindAsync(exampleGenre.Id);

        Assert.NotNull(dbGenre);
        Assert.Equal(exampleGenre.Name, dbGenre!.Name);
        Assert.Equal(exampleGenre.IsActive, dbGenre!.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, dbGenre.CreatedAt);

        var genreCategoriesRelations = await assertDbContext
            .GenresCategories.Where(r => r.GenreId == exampleGenre.Id)
            .ToListAsync();

        Assert.Equal(categoriesListExample.Count, genreCategoriesRelations.Count);

        foreach (var relation in genreCategoriesRelations)
        {
            var expected = categoriesListExample
                .FirstOrDefault(x => x.Id == relation.CategoryId);
            Assert.NotNull(expected);
        }
    }

    [Fact(DisplayName = nameof(UpdateRemovingRelations))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task UpdateRemovingRelations()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoriesListExample = _fixture.GetExampleCategoryList(3);
        await dbContext.Categories.AddRangeAsync(categoriesListExample);

        var exampleGenre = _fixture
            .GetExampleGenre(categoriesIds: categoriesListExample.Select(x => x.Id).ToList());

        await dbContext.Genres.AddAsync(exampleGenre);

        foreach (var categoryId in exampleGenre.Categories)
        {
            var relation = new GenresCategories(categoryId, exampleGenre.Id);
            await dbContext.GenresCategories.AddAsync(relation);
        }
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var actDbContext = _fixture.CreateDbContext(true);

        var genreRepository = new Repository.GenreRepository(actDbContext);

        exampleGenre.Update(_fixture.GetValidGenreName());
        if (exampleGenre.IsActive)
            exampleGenre.Deactivate();
        else
            exampleGenre.Activate();
        exampleGenre.RemoveAllCategories();

        await genreRepository
            .Update(exampleGenre, CancellationToken.None);
        await actDbContext.SaveChangesAsync(CancellationToken.None);

        var assertDbContext = _fixture.CreateDbContext(true);

        var dbGenre = await assertDbContext
            .Genres.FindAsync(exampleGenre.Id);

        Assert.NotNull(dbGenre);
        Assert.Equal(exampleGenre.Name, dbGenre!.Name);
        Assert.Equal(exampleGenre.IsActive, dbGenre!.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, dbGenre.CreatedAt);

        var genreCategoriesRelations = await assertDbContext
            .GenresCategories.Where(r => r.GenreId == exampleGenre.Id)
            .ToListAsync();

        Assert.Empty(genreCategoriesRelations);

        foreach (var relation in genreCategoriesRelations)
        {
            var expected = categoriesListExample
                .FirstOrDefault(x => x.Id == relation.CategoryId);
            Assert.NotNull(expected);
        }
    }

    [Fact(DisplayName = nameof(UpdateReplacingRelations))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task UpdateReplacingRelations()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();

        var categoriesListExample = _fixture.GetExampleCategoryList(3);
        var updateCategoriesListExample = _fixture.GetExampleCategoryList(3);
        await dbContext.Categories.AddRangeAsync(categoriesListExample);
        await dbContext.Categories.AddRangeAsync(updateCategoriesListExample);

        var exampleGenre = _fixture
            .GetExampleGenre(categoriesIds: categoriesListExample.Select(x => x.Id).ToList());

        await dbContext.Genres.AddAsync(exampleGenre);

        foreach (var categoryId in exampleGenre.Categories)
        {
            var relation = new GenresCategories(categoryId, exampleGenre.Id);
            await dbContext.GenresCategories.AddAsync(relation);
        }
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var actDbContext = _fixture.CreateDbContext(true);

        var genreRepository = new Repository.GenreRepository(actDbContext);

        exampleGenre.Update(_fixture.GetValidGenreName());
        if (exampleGenre.IsActive)
            exampleGenre.Deactivate();
        else
            exampleGenre.Activate();
        exampleGenre.RemoveAllCategories();

        updateCategoriesListExample.ForEach(
            category => exampleGenre.AddCategory(category.Id)
        );

        await genreRepository
            .Update(exampleGenre, CancellationToken.None);
        await actDbContext.SaveChangesAsync(CancellationToken.None);

        var assertDbContext = _fixture.CreateDbContext(true);

        var dbGenre = await assertDbContext
            .Genres.FindAsync(exampleGenre.Id);

        Assert.NotNull(dbGenre);
        Assert.Equal(exampleGenre.Name, dbGenre!.Name);
        Assert.Equal(exampleGenre.IsActive, dbGenre!.IsActive);
        Assert.Equal(exampleGenre.CreatedAt, dbGenre.CreatedAt);

        var genreCategoriesRelations = await assertDbContext
            .GenresCategories.Where(r => r.GenreId == exampleGenre.Id)
            .ToListAsync();

        Assert.Equal(updateCategoriesListExample.Count, genreCategoriesRelations.Count);

        foreach (var relation in genreCategoriesRelations)
        {
            var expected = updateCategoriesListExample
                .FirstOrDefault(x => x.Id == relation.CategoryId);
            Assert.NotNull(expected);
        }
    }

    [Fact(DisplayName = nameof(SearchReturnsItemsAndTotal))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task SearchReturnsItemsAndTotal()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();
        var exampleGenresList = _fixture.GetExampleListGenres(10);

        await dbContext.AddRangeAsync(exampleGenresList);
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var actDbContext = _fixture.CreateDbContext(true);
        var genreRepository = new Repository.GenreRepository(actDbContext);

        var searchInput = new SearchInput(1, 20, "", "", ESearchOrder.Asc);
        var searchResult = await genreRepository
            .Search(searchInput, CancellationToken.None);

        Assert.NotNull(searchResult);
        Assert.Equal(searchInput.Page, searchResult.CurrentPage);
        Assert.Equal(searchInput.PerPage, searchResult.PerPage);
        Assert.Equal(exampleGenresList.Count, searchResult.Total);
        Assert.Equal(exampleGenresList.Count, searchResult.Items.Count);

        foreach (var resultItem in searchResult.Items)
        {
            var exampleGenre = exampleGenresList
                .Find(x => x.Id == resultItem.Id);
            Assert.NotNull(exampleGenre);
            Assert.Equal(resultItem.Name, exampleGenre!.Name);
            Assert.Equal(resultItem.IsActive, exampleGenre!.IsActive);
            Assert.Equal(resultItem.CreatedAt, exampleGenre!.CreatedAt);
        }
    }

    [Fact(DisplayName = nameof(SearchReturnsRelations))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task SearchReturnsRelations()
    {
        AppDbContext dbContext = _fixture.CreateDbContext();
        var exampleGenresList = _fixture.GetExampleListGenres(10);
        await dbContext.AddRangeAsync(exampleGenresList);

        var random = new Random();
        exampleGenresList.ForEach(exampleGenre =>
        {
            var categoriesListToRelations = _fixture
                .GetExampleCategoryList(random.Next(0, 4));

            if (categoriesListToRelations.Count > 0)
            {
                categoriesListToRelations.ForEach(
                    category => exampleGenre.AddCategory(category.Id)
                );
                dbContext.Categories.AddRange(categoriesListToRelations);
                var relationsToAdd = categoriesListToRelations
                    .Select(
                        category => new GenresCategories(category.Id, exampleGenre.Id)
                    ).ToList();
                dbContext.GenresCategories.AddRange(relationsToAdd);
            }
        });
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var actDbContext = _fixture.CreateDbContext(true);
        var genreRepository = new Repository.GenreRepository(actDbContext);

        var searchInput = new SearchInput(1, 20, "", "", ESearchOrder.Asc);
        var searchResult = await genreRepository
            .Search(searchInput, CancellationToken.None);

        Assert.NotNull(searchResult);
        Assert.Equal(searchInput.Page, searchResult.CurrentPage);
        Assert.Equal(searchInput.PerPage, searchResult.PerPage);
        Assert.Equal(exampleGenresList.Count, searchResult.Total);
        Assert.Equal(exampleGenresList.Count, searchResult.Items.Count);

        foreach (var resultItem in searchResult.Items)
        {
            var exampleGenre = exampleGenresList
                .Find(x => x.Id == resultItem.Id);
            Assert.NotNull(exampleGenre);
            Assert.Equal(resultItem.Name, exampleGenre!.Name);
            Assert.Equal(resultItem.IsActive, exampleGenre!.IsActive);
            Assert.Equal(resultItem.CreatedAt, exampleGenre!.CreatedAt);

            Assert.Equal(exampleGenre.Categories.Count, resultItem.Categories.Count);
            Assert.Equal(resultItem.Categories, exampleGenre.Categories);
            //foreach (var resultItemCategoryId in resultItem.Categories)
            //{
            //    var expectedCategory = exampleGenre.Categories
            //        .FirstOrDefault(x => x == resultItemCategoryId);
            //    Assert.NotEqual(default, expectedCategory);
            //}
        }
    } 

    [Fact(DisplayName = nameof(SearchReturnsEmptyWhenPersistenceIsEmpty))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    public async Task SearchReturnsEmptyWhenPersistenceIsEmpty()
    {
        var actDbContext = _fixture.CreateDbContext();
        var genreRepository = new Repository.GenreRepository(actDbContext);

        var searchInput = new SearchInput(1, 20, "", "", ESearchOrder.Asc);
        var searchResult = await genreRepository
            .Search(searchInput, CancellationToken.None);

        Assert.NotNull(searchResult);
        Assert.Equal(searchInput.Page, searchResult.CurrentPage);
        Assert.Equal(searchInput.PerPage, searchResult.PerPage);
        Assert.Equal(0, searchResult.Total);
        Assert.Equal(0, searchResult.Items.Count);        
    }

    [Theory(DisplayName = nameof(SearchReturnsPagineted))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
    [InlineData(10, 1, 5, 5)]
    [InlineData(10, 2, 5, 5)]
    [InlineData(7, 2, 5, 2)]
    [InlineData(7, 3, 5, 0)]
    public async Task SearchReturnsPagineted(
        int quantityToGenerate,
        int page,
        int perPage,
        int expectedQuantityItems)
    {
        AppDbContext dbContext = _fixture.CreateDbContext();
        var exampleGenresList = _fixture.GetExampleListGenres(quantityToGenerate);
        await dbContext.AddRangeAsync(exampleGenresList);

        var random = new Random();
        exampleGenresList.ForEach(exampleGenre =>
        {
            var categoriesListToRelations = _fixture
                .GetExampleCategoryList(random.Next(0, 4));

            if (categoriesListToRelations.Count > 0)
            {
                categoriesListToRelations.ForEach(
                    category => exampleGenre.AddCategory(category.Id)
                );
                dbContext.Categories.AddRange(categoriesListToRelations);
                var relationsToAdd = categoriesListToRelations
                    .Select(
                        category => new GenresCategories(category.Id, exampleGenre.Id)
                    ).ToList();
                dbContext.GenresCategories.AddRange(relationsToAdd);
            }
        });
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var actDbContext = _fixture.CreateDbContext(true);
        var genreRepository = new Repository.GenreRepository(actDbContext);

        var searchInput = new SearchInput(page, perPage, "", "", ESearchOrder.Asc);
        var searchResult = await genreRepository
            .Search(searchInput, CancellationToken.None);

        Assert.NotNull(searchResult);
        Assert.Equal(searchInput.Page, searchResult.CurrentPage);
        Assert.Equal(searchInput.PerPage, searchResult.PerPage);
        Assert.Equal(exampleGenresList.Count, searchResult.Total);
        Assert.Equal(expectedQuantityItems, searchResult.Items.Count);

        foreach (var resultItem in searchResult.Items)
        {
            var exampleGenre = exampleGenresList
                .Find(x => x.Id == resultItem.Id);
            Assert.NotNull(exampleGenre);
            Assert.Equal(resultItem.Name, exampleGenre!.Name);
            Assert.Equal(resultItem.IsActive, exampleGenre!.IsActive);
            Assert.Equal(resultItem.CreatedAt, exampleGenre!.CreatedAt);

            Assert.Equal(exampleGenre.Categories.Count, resultItem.Categories.Count);
            Assert.Equal(resultItem.Categories, exampleGenre.Categories);
        }
    }

    [Theory(DisplayName = nameof(SearchByText))]
    [Trait("Integration/Infra.Data", "GenreRepository - Repositories")]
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
        int expectedQuantityTotalItems)
    {
        AppDbContext dbContext = _fixture.CreateDbContext();
        var exampleGenresList = _fixture.GetExampleListGenresByNames(
            new List<string>()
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
            }
        );
        await dbContext.AddRangeAsync(exampleGenresList);

        var random = new Random();
        exampleGenresList.ForEach(exampleGenre =>
        {
            var categoriesListToRelations = _fixture
                .GetExampleCategoryList(random.Next(0, 4));

            if (categoriesListToRelations.Count > 0)
            {
                categoriesListToRelations.ForEach(
                    category => exampleGenre.AddCategory(category.Id)
                );
                dbContext.Categories.AddRange(categoriesListToRelations);
                var relationsToAdd = categoriesListToRelations
                    .Select(
                        category => new GenresCategories(category.Id, exampleGenre.Id)
                    ).ToList();
                dbContext.GenresCategories.AddRange(relationsToAdd);
            }
        });
        await dbContext.SaveChangesAsync(CancellationToken.None);

        var actDbContext = _fixture.CreateDbContext(true);
        var genreRepository = new Repository.GenreRepository(actDbContext);

        var searchInput = new SearchInput(page, perPage, search, "", ESearchOrder.Asc);
        var searchResult = await genreRepository
            .Search(searchInput, CancellationToken.None);

        Assert.NotNull(searchResult);
        Assert.Equal(searchInput.Page, searchResult.CurrentPage);
        Assert.Equal(searchInput.PerPage, searchResult.PerPage);
        Assert.Equal(expectedQuantityTotalItems, searchResult.Total);
        Assert.Equal(expectedQuantityItemsReturned, searchResult.Items.Count);

        foreach (var resultItem in searchResult.Items)
        {
            var exampleGenre = exampleGenresList
                .Find(x => x.Id == resultItem.Id);
            Assert.NotNull(exampleGenre);
            Assert.Equal(resultItem.Name, exampleGenre!.Name);
            Assert.Equal(resultItem.IsActive, exampleGenre!.IsActive);
            Assert.Equal(resultItem.CreatedAt, exampleGenre!.CreatedAt);

            Assert.Equal(exampleGenre.Categories.Count, resultItem.Categories.Count);
            Assert.Equal(resultItem.Categories, exampleGenre.Categories);
        }
    }
}
