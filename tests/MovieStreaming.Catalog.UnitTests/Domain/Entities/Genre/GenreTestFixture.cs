using DomainEntity = MovieStreaming.Catalog.Domain.Entities;

using MovieStreaming.Catalog.UnitTests.Common;

namespace MovieStreaming.Catalog.UnitTests.Domain.Entities.Genre;

[CollectionDefinition(nameof(GenreTestFixture))]
public class GenreTestFixtureCollection : ICollectionFixture<GenreTestFixture> { }

public class GenreTestFixture : BaseFixture
{
    public string GetValidName()
        => Faker.Commerce.Categories(1)[0];

    public DomainEntity.Genre GetExampleGenre(bool isActive = true)
        => new(
            GetValidName(),
            isActive
        );
}
