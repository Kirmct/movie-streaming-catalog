using MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.Common;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.DeleteCategory;

[CollectionDefinition(nameof(DeleteCategoryTestFixture))]
public class DeleteCategoryTestFixtureCollection : ICollectionFixture<DeleteCategoryTestFixture>
{ }

public class DeleteCategoryTestFixture
    : CategoryUseCasesBaseFixture
{
}
