using MovieStreaming.Catalog.UnitTests.Application.Genre.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.UpdateGenre;

[CollectionDefinition(nameof(UpdateGenreTestFixture))]
public class UpdateGenreTestCollection
    : ICollectionFixture<UpdateGenreTestFixture>
{ }

public class UpdateGenreTestFixture
    : GenreUseCaseBaseFixture
{
}
