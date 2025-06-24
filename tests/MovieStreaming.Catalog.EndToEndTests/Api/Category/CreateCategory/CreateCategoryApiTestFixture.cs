using MovieStreaming.Catalog.Application.UseCases.Category.CreateCategory;
using MovieStreaming.Catalog.EndToEndTests.Api.Category.Common;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.CreateCategory;

[CollectionDefinition(nameof(CreateCategoryApiTestFixture))]
public class CreateCategoryApiTestFixtureCollection
    : ICollectionFixture<CreateCategoryApiTestFixture>
{ }

public class CreateCategoryApiTestFixture
    : CategoryBaseFixture
{
    public CreateCategoryInput GetExampleInput()
        => new(
            GetValidCategoryName(),
            GetValidCategoryDescription(), 
            GetRandomBoolean()
        );
}
