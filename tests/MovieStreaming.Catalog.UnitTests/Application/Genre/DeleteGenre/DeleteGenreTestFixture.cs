using MovieStreaming.Catalog.UnitTests.Application.Genre.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.DeleteGenre;

[CollectionDefinition(nameof(DeleteGenreTestFixture))]
public class DeleteGenreTestFixtureCollection
    : ICollectionFixture<DeleteGenreTestFixture>
{ }

public class DeleteGenreTestFixture
    : GenreUseCaseBaseFixture
{
}
