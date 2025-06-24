using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieStreaming.Catalog.Api.ApiModels.Response;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;
using MovieStreaming.Catalog.Application.UseCases.Category.CreateCategory;
using System.Net;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.CreateCategory;
[Collection(nameof(CreateCategoryApiTestFixture))]
public class CreateCategoryApiTest
    : IDisposable
{
    private readonly CreateCategoryApiTestFixture _fixture;

    public CreateCategoryApiTest(CreateCategoryApiTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(CreateCategory))]
    [Trait("EndToEnd/Api", "Category/Create - Endpoints")]
    public async Task CreateCategory()
    {
        var input = _fixture.GetExampleInput();

        var (response, output) = await _fixture.ApiClient
            .Post<ApiResponse<CategoryModelOutput>>(
                "/categories",
                input
            );

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.Created, response!.StatusCode);

        Assert.NotNull(output);
        Assert.NotNull(output!.Data);
        Assert.Equal(input.Name, output!.Data.Name);
        Assert.Equal(input.Description, output.Data.Description);
        Assert.NotEqual(default, output.Data.Id);
        Assert.NotEqual(default, output.Data.CreatedAt);
        Assert.NotEqual(default, output.Data.CreatedAt);

        var dbCategory = await _fixture.Persistence
            .GetById(output.Data.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(input.Description, dbCategory.Description);
        Assert.NotEqual(default, dbCategory.Id);
        Assert.NotEqual(default, dbCategory.CreatedAt);
    }
        

    [Theory(DisplayName = nameof(ErrorWhenCantIntantiatAggregate))]
    [Trait("EndToEnd/Api", "Category/Create - Endpoints")]
    [MemberData(
        nameof(CreateCategoryApiTestDataGenerator.GetInvalidInputs),        
        MemberType = typeof(CreateCategoryApiTestDataGenerator)
    )]
    public async Task ErrorWhenCantIntantiatAggregate(
        CreateCategoryInput input,
        string expectedDetail)
    {

        var (response, output) = await _fixture.ApiClient
            .Post<ProblemDetails>(
                "/categories",
                input
            );

        Assert.NotNull(response);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal("One or more validation errors ocurred", output!.Title);
        Assert.Equal("UnprocessableEntity", output!.Type); 
        Assert.Equal(StatusCodes.Status422UnprocessableEntity, output!.Status);
        Assert.Equal(expectedDetail, output!.Detail);
    }

    public void Dispose()
        => _fixture.CleanPersistence();
}
