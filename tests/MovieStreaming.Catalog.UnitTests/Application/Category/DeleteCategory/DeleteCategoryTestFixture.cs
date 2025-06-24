using MovieStreaming.Catalog.UnitTests.Application.Category.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Category.DeleteCategory;


[CollectionDefinition(nameof(DeleteCategoryTestFixture))]
public class DeleteCategoryTestFixtureCollection : ICollectionFixture<DeleteCategoryTestFixture>
{ }

public class DeleteCategoryTestFixture : CategoryUseCaseBaseFixture
{
    public DeleteCategoryTestFixture() : base()
    { }
}
