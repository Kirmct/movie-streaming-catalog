using MovieStreaming.Catalog.Application.UseCases.Category.GetCategory;
using MovieStreaming.Catalog.EndToEndTests.Api.Category.Common;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.GetCategory;

[CollectionDefinition(nameof(GetCategoryApiTestFixture))]
public class GetCategoryApiTestFixtureCollection
    : ICollectionFixture<GetCategoryApiTestFixture>
{ }
public class GetCategoryApiTestFixture
    : CategoryBaseFixture
{    
}
