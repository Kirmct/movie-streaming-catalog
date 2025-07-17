using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Application.Exceptions;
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
}
