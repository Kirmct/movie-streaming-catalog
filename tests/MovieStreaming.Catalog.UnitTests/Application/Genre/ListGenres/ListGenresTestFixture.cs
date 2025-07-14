using MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.UnitTests.Application.Genre.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.ListGenres;

[CollectionDefinition(nameof(ListGenresTestFixture))]
public class ListGenresTestFixtureCollection
    : ICollectionFixture<ListGenresTestFixture>
{ }
public class ListGenresTestFixture
    : GenreUseCaseBaseFixture
{

    public ListGenresInput GetExampleInput()
    {
        var random = new Random();

        return new ListGenresInput(
            page: random.Next(1, 10),
            perPage: random.Next(15, 100),
            search: Faker.Commerce.ProductName(),
            sort: Faker.Commerce.ProductName(),
            dir: random.Next(0, 10) > 5
                ? ESearchOrder.Asc : ESearchOrder.Desc
        );
    }
}
