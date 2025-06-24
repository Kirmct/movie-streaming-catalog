using MovieStreaming.Catalog.Api.ApiModels.Category;
using MovieStreaming.Catalog.Application.UseCases.Category.UpdateCategory;
using MovieStreaming.Catalog.EndToEndTests.Api.Category.Common;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.UpdateCategory;

[CollectionDefinition(nameof(UpdateCategoryApiTestFixture))]
public class UpdateCategoryApiTestFixtureCollection
    : ICollectionFixture<UpdateCategoryApiTestFixture>
{ }

public class UpdateCategoryApiTestFixture
    : CategoryBaseFixture
{

    public UpdateCategoryApiInput GetExampleInput()
        => new UpdateCategoryApiInput(
            GetValidCategoryName(),
            GetValidCategoryDescription(),
            GetRandomBoolean());       
    
}
