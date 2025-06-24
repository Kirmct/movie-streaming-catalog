using MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.Common;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.GetCategory;

[CollectionDefinition(nameof(GetCategoryTestFixture))]
public class GetCategoryTestFixtureCollection : ICollectionFixture<GetCategoryTestFixture>
{ }
public class GetCategoryTestFixture
    : CategoryUseCasesBaseFixture
{
}
