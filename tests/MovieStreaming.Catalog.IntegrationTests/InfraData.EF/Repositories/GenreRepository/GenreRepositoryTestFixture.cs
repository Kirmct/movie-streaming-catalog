using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.IntegrationTests.Base;
using System.Runtime.Intrinsics.Arm;

namespace MovieStreaming.Catalog.IntegrationTests.InfraData.EF.Repositories.GenreRepository;

[CollectionDefinition(nameof(GenreRepositoryTestFixture))]
public class GenreRepositoryTestFixtureCollection
    : ICollectionFixture<GenreRepositoryTestFixture>
{ }

public class GenreRepositoryTestFixture
    : BaseFixture
{
    public string GetValidGenreName()
       => Faker.Commerce.Categories(1)[0];

    public Genre GetExampleGenre(
        bool? isActive = null,
        List<Guid>? categoriesIds = null,
        string? name = null)
    {
        var genre = new Genre(
            name ?? GetValidGenreName(),
            isActive ?? GetRandomBoolean()
        );

        categoriesIds?.ForEach(
            genre.AddCategory
        );

        return genre;
    }

    public List<Guid> GetRandomIdsList(int? count = null)
        => Enumerable.Range(1, count ?? (new Random().Next(1, 10)))
            .Select(_ => Guid.NewGuid())
            .ToList();

    public List<Genre> GetExampleListGenres(
        int count = 10)
        => Enumerable.Range(1, count)
            .Select(_ =>GetExampleGenre()).ToList();

    public List<Genre> GetExampleListGenresByNames(List<string> names)
        => names
            .Select(n => GetExampleGenre(name: n)
        ).ToList();

    public string GetValidCategoryName()
    {
        var categoryName = "";
        while (categoryName.Length < 3)
            categoryName = Faker.Commerce.Categories(1)[0];

        if (categoryName.Length > 255)
            categoryName = categoryName.Substring(0, 255);

        return categoryName;
    }

    public string GetValidCategoryDescription()
    {
        var categoryDescription = Faker.Commerce.ProductDescription();

        if (categoryDescription.Length > 10_000)
            categoryDescription = categoryDescription.Substring(0, 255);

        return categoryDescription;
    }

    public Category GetExampleCategory()
        => new(
            GetValidCategoryName(),
            GetValidCategoryDescription(),
            GetRandomBoolean()
        );

    public List<Category> GetExampleCategoryList(int lenght = 10)
     => Enumerable.Range(1, lenght)
        .Select(_ => GetExampleCategory()).ToList();
}
