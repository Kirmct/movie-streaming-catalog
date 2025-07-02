using MovieStreaming.Catalog.Application.UseCases.Genre.CreateGenre;
using MovieStreaming.Catalog.UnitTests.Application.Genre.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.CreateGenre;

[CollectionDefinition(nameof(CreateGenreTestFixture))]
public class CreateGenreTestFixtureCollection
    : ICollectionFixture<CreateGenreTestFixture>
{ }

public class CreateGenreTestFixture
    : GenreUseCaseBaseFixture
{
    public CreateGenreInput GetExampleInput()
        => new(
            GetValidGenreName(),
            GetRandomBoolean()
        );

    public CreateGenreInput GetExampleInput(string? name)
        => new(
            name!,
            GetRandomBoolean()
        );

    public CreateGenreInput GetExampleInputWithCategories()
    {
        var numberOfCategoriesId = new Random().Next(1,10);
        var categoriesId = Enumerable.Range(1, numberOfCategoriesId)
            .Select(_ => Guid.NewGuid()).ToList();

        return new(
            GetValidGenreName(),
            GetRandomBoolean(),
            categoriesId
        );
    }
}
