using Bogus.DataSets;
using MovieStreaming.Catalog.Domain.Exceptions;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.UnitTests.Domain.Entities.Genre;

[Collection(nameof(GenreTestFixture))]
public class GenreTest
{
    private readonly GenreTestFixture _fixture;

    public GenreTest(GenreTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(Intantiate))]
    [Trait("Domain", "Genre - Aggregates")]
    public void Intantiate()
    {
        var validName = _fixture.GetValidName();
        var datetimeBefore = DateTime.Now;
        var genre = new DomainEntity.Genre(validName);
        var datetimeAfter = DateTime.Now.AddSeconds(1);

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.Equal(validName, genre.Name);
        Assert.True(genre.IsActive);
        Assert.NotEqual(default, genre.CreatedAt);
        Assert.True(genre.CreatedAt < datetimeAfter);
        Assert.True(genre.CreatedAt > datetimeBefore);
    }

    [Theory(DisplayName = nameof(IntantiateWithIsActive))]
    [Trait("Domain", "Genre - Aggregates")]
    [InlineData(true)]
    [InlineData(false)]
    public void IntantiateWithIsActive(bool isActive)
    {
        var validName = _fixture.GetValidName();
        var datetimeBefore = DateTime.Now;
        var genre = new DomainEntity.Genre(validName, isActive);
        var datetimeAfter = DateTime.Now.AddSeconds(1);

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.Equal(validName, genre.Name);
        Assert.Equal(isActive, genre.IsActive);
        Assert.NotEqual(default, genre.CreatedAt);
        Assert.True(genre.CreatedAt < datetimeAfter);
        Assert.True(genre.CreatedAt > datetimeBefore);
    }


    [Theory(DisplayName = nameof(InstantiateThrowWhenNameIsEmpty))]
    [Trait("Domain", "Genre - Aggregates")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void InstantiateThrowWhenNameIsEmpty(string? name)
    {
        var action = () => new DomainEntity.Genre(name!);

        var exception = Assert.Throws<EntityValidationException>(action);
        Assert.Equal("Name should not be null or empty", exception.Message);
    }

    [Theory(DisplayName = nameof(Activate))]
    [Trait("Domain", "Genre - Aggregates")]
    [InlineData(true)]
    [InlineData(false)]
    public void Activate(bool isActive)
    {
        var genre = _fixture.GetExampleGenre(isActive);

        genre.Activate();

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.True(genre.IsActive);
        Assert.NotEqual(default, genre.CreatedAt);
    }

    [Theory(DisplayName = nameof(Deactivate))]
    [Trait("Domain", "Genre - Aggregates")]
    [InlineData(true)]
    [InlineData(false)]
    public void Deactivate(bool isActive)
    {
        var genre = _fixture.GetExampleGenre(isActive);

        genre.Deactivate();

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.False(genre.IsActive);
        Assert.NotEqual(default, genre.CreatedAt);
    }

    [Fact(DisplayName = nameof(Update))]
    [Trait("Domain", "Genre - Aggregates")]
    public void Update()
    {
        var genre = _fixture.GetExampleGenre();

        var newGenreName = _fixture.GetValidName();
        var oldIsActive = genre.IsActive;

        genre.Update(newGenreName);

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.Equal(newGenreName, genre.Name);
        Assert.Equal(oldIsActive, genre.IsActive);
        Assert.NotEqual(default, genre.CreatedAt);
    }

    [Theory(DisplayName = nameof(UpdateThrowWhenNameIsEmpty))]
    [Trait("Domain", "Genre - Aggregates")]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void UpdateThrowWhenNameIsEmpty(string? newGenreName)
    {
        var genre = _fixture.GetExampleGenre();
        var action = () => genre.Update(newGenreName!);

        var exception = Assert.Throws<EntityValidationException>(action);
        Assert.Equal("Name should not be null or empty", exception.Message);  
    }

    [Fact(DisplayName = nameof(AddCategory))]
    [Trait("Domain", "Genre - Aggregates")]
    public void AddCategory()
    {
        var genre = _fixture.GetExampleGenre();
        var categoryGuid = Guid.NewGuid();

        genre.AddCategory(categoryGuid);

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.Equal(1, genre.Categories.Count);
        Assert.Contains(categoryGuid, genre.Categories);
    }

    [Fact(DisplayName = nameof(AddTwoCategories))]
    [Trait("Domain", "Genre - Aggregates")]
    public void AddTwoCategories()
    {
        var genre = _fixture.GetExampleGenre();
        var categoryGuid1 = Guid.NewGuid();
        var categoryGuid2 = Guid.NewGuid();

        genre.AddCategory(categoryGuid1);
        genre.AddCategory(categoryGuid2);

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.Equal(2, genre.Categories.Count);
        Assert.Contains(categoryGuid1, genre.Categories);
        Assert.Contains(categoryGuid2, genre.Categories);
    }

    [Fact(DisplayName = nameof(RemoveCategories))]
    [Trait("Domain", "Genre - Aggregates")]
    public void RemoveCategories()
    {
        var exampleGuid = Guid.NewGuid();
        var genre = _fixture.GetExampleGenre(
            categoriesIdList: new List<Guid>() 
            {
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid(),
                exampleGuid,
                Guid.NewGuid()
            }
        );

        genre.RemoveCategory(exampleGuid);

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.Equal(4, genre.Categories.Count);
        Assert.DoesNotContain(exampleGuid, genre.Categories);
    }

    [Fact(DisplayName = nameof(RemoveAllCategories))]
    [Trait("Domain", "Genre - Aggregates")]
    public void RemoveAllCategories()
    {
        var genre = _fixture.GetExampleGenre(
            categoriesIdList: new List<Guid>()
            {
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid(),
                 Guid.NewGuid(),
                Guid.NewGuid()
            }
        );

        genre.RemoveAllCategories();

        Assert.NotNull(genre);
        Assert.NotEqual(default, genre.Id);
        Assert.Equal(0, genre.Categories.Count);
    }
}
