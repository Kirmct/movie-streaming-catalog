using MovieStreaming.Catalog.UnitTests.Application.Category.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Category.GetCategory;

[CollectionDefinition(nameof(GetCategoryTestFixture))]
public class GetCategoryTestFixtureCollection : ICollectionFixture<GetCategoryTestFixture>
{ }

public class GetCategoryTestFixture : CategoryUseCaseBaseFixture
{
    public GetCategoryTestFixture() : base()
    { }
}
