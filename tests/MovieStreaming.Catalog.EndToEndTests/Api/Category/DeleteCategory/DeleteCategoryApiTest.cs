using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.DeleteCategory;

[Collection(nameof(DeleteCategoryApiTestFixture))]
public class DeleteCategoryApiTest
    : IDisposable
{
    private readonly DeleteCategoryApiTestFixture _fixture;

    public DeleteCategoryApiTest(DeleteCategoryApiTestFixture fixture)
        =>  _fixture = fixture;

    [Fact(DisplayName = nameof(DeleteCategory))]
    [Trait("EndToEnd/Api", "Category/Delete - Endpoints")]
    public async Task DeleteCategory()
    {
        var categoriesList = _fixture.GetExampleCategoriesList(15);
        await _fixture.Persistence.InsertList(categoriesList);
        var exampleCategory = categoriesList[10];

        var (response, output) = await _fixture.ApiClient
            .Delete<object>(
                $"/categories/{exampleCategory.Id}"
            );

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.NoContent, response!.StatusCode);
        Assert.Null(output);

        var persistenceCategory = await _fixture.Persistence.GetById(exampleCategory.Id);
        Assert.Null(persistenceCategory);
    }

    [Fact(DisplayName = nameof(ErrorWhenNotFound))]
    [Trait("EndToEnd/Api", "Category/Delete - Endpoints")]
    public async Task ErrorWhenNotFound()
    {
        var categoriesList = _fixture.GetExampleCategoriesList(15);
        await _fixture.Persistence.InsertList(categoriesList);
        var randomGuid = Guid.NewGuid();

        var (response, output) = await _fixture.ApiClient
            .Delete<ProblemDetails>(
                $"/categories/{randomGuid}"
            );

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.NotFound, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal("Not Found", output!.Title);
        Assert.Equal("Not Found", output!.Type);
        Assert.Equal(StatusCodes.Status404NotFound, output!.Status);
        Assert.Equal($"Category '{randomGuid}' not found.", output!.Detail);
    }

    public void Dispose()
        => _fixture.CleanPersistence();
}
