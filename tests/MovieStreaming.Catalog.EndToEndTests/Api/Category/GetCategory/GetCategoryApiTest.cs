using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieStreaming.Catalog.Api.ApiModels.Response;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;
using MovieStreaming.Catalog.EndToEndTests.Extensions.DateTime;
using System.Net;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.GetCategory;

[Collection(nameof(GetCategoryApiTestFixture))]
public class GetCategoryApiTest
    : IDisposable
{
    private readonly GetCategoryApiTestFixture _fixture;

    public GetCategoryApiTest(GetCategoryApiTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(GetCategory))]
    [Trait("EndToEnd/Api","Category/Get - Endpoints")]
    public async Task GetCategory()
    {
        var exampleCategoriesList = _fixture.GetExampleCategoriesList(20);
        await _fixture.Persistence.InsertList(exampleCategoriesList);
        var exampleCategory = exampleCategoriesList[10];

        var (response, output) = await _fixture.ApiClient
            .Get<ApiResponse<CategoryModelOutput>>(
                $"/categories/{exampleCategory.Id}"
            );

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.NotNull(output!.Data);
        Assert.Equal(exampleCategory.Id, output!.Data.Id);
        Assert.Equal(exampleCategory.Name, output!.Data.Name);
        Assert.Equal(exampleCategory.Description, output.Data.Description);
        Assert.Equal(exampleCategory.IsActive, output.Data.IsActive);
        Assert.Equal(exampleCategory.CreatedAt.TrimMillisseconds(), output.Data.CreatedAt.TrimMillisseconds());
    }

    [Fact(DisplayName = nameof(ErrorWhenNotFound))]
    [Trait("EndToEnd/Api", "Category/Get - Endpoints")]
    public async Task ErrorWhenNotFound()
    {
        var exampleCategoriesList = _fixture.GetExampleCategoriesList(20);
        await _fixture.Persistence.InsertList(exampleCategoriesList);
        var randomGuid = Guid.NewGuid();

        var (response, output) = await _fixture.ApiClient
            .Get<ProblemDetails>(
                $"/categories/{randomGuid}"
            );

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.NotFound, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal(StatusCodes.Status404NotFound, output!.Status);
        Assert.Equal("Not Found", output!.Title);
        Assert.Equal("Not Found", output!.Type);
        Assert.Equal($"Category '{randomGuid}' not found.", output!.Detail);
    }

    public void Dispose()
        => _fixture.CleanPersistence();
}
