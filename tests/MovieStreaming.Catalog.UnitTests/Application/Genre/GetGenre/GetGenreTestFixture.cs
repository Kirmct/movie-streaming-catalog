using MovieStreaming.Catalog.UnitTests.Application.Genre.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.GetGenre;

[CollectionDefinition(nameof(GetGenreTestFixture))]
public class GetGenreTestFixtureCollection
    : ICollectionFixture<GetGenreTestFixture>
{ }

public class GetGenreTestFixture
    : GenreUseCaseBaseFixture
{
}
