using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MovieStreaming.Catalog.Api.ApiModels.Category;
using MovieStreaming.Catalog.Api.ApiModels.Response;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;
using System.Net;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.UpdateCategory;

[Collection(nameof(UpdateCategoryApiTestFixture))]
public class UpdateCategoryApiTest
    : IDisposable
{
    private readonly UpdateCategoryApiTestFixture _fixture;

    public UpdateCategoryApiTest(UpdateCategoryApiTestFixture fixture)
        => _fixture = fixture;

    [Fact(DisplayName = nameof(UpdateCategory))]
    [Trait("EndToEnd/Api", "Category/Update - Endpoints")]
    public async Task UpdateCategory()
    {
        var categoriesList = _fixture.GetExampleCategoriesList(15);
        await _fixture.Persistence.InsertList(categoriesList);
        var exampleCategory = categoriesList[10];
        var input = _fixture.GetExampleInput();

        var (response, output) = await _fixture.ApiClient
            .Put<ApiResponse<CategoryModelOutput>>(
                $"/categories/{exampleCategory.Id}",
                input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.NotNull(output!.Data);
        Assert.Equal(input.Name, output!.Data.Name);
        Assert.Equal(input.Description, output.Data.Description);
        Assert.Equal(input.IsActive, output.Data.IsActive);
        Assert.Equal(exampleCategory.Id, output.Data.Id);

        var dbCategory = await _fixture.Persistence
            .GetById(exampleCategory.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(input.Description, dbCategory.Description);
        Assert.Equal(exampleCategory.Id, dbCategory.Id);
        Assert.Equal(input.IsActive, dbCategory.IsActive);
    }

    [Fact(DisplayName = nameof(UpdateCategoryOnlyName))]
    [Trait("EndToEnd/Api", "Category/Update - Endpoints")]
    public async Task UpdateCategoryOnlyName()
    {
        var categoriesList = _fixture.GetExampleCategoriesList(15);
        await _fixture.Persistence.InsertList(categoriesList);
        var exampleCategory = categoriesList[10];
        var input = new UpdateCategoryApiInput(_fixture.GetValidCategoryName());

        var (response, output) = await _fixture.ApiClient
            .Put<ApiResponse<CategoryModelOutput>>(
                $"/categories/{exampleCategory.Id}",
                input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.NotNull(output!.Data);
        Assert.Equal(input.Name, output!.Data.Name);
        Assert.Equal(exampleCategory.Description, output.Data.Description);
        Assert.Equal(exampleCategory.IsActive, output.Data.IsActive);
        Assert.Equal(exampleCategory.Id, output.Data.Id);

        var dbCategory = await _fixture.Persistence
            .GetById(exampleCategory.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(exampleCategory.Description, dbCategory.Description);
        Assert.Equal(exampleCategory.IsActive, dbCategory.IsActive);
    }

    [Fact(DisplayName = nameof(UpdateCategoryNameAndDescription))]
    [Trait("EndToEnd/Api", "Category/Update - Endpoints")]
    public async Task UpdateCategoryNameAndDescription()
    {
        var categoriesList = _fixture.GetExampleCategoriesList(15);
        await _fixture.Persistence.InsertList(categoriesList);
        var exampleCategory = categoriesList[10];
        var input = new UpdateCategoryApiInput(
            _fixture.GetValidCategoryName(),
            _fixture.GetValidCategoryDescription());

        var (response, output) = await _fixture.ApiClient
            .Put<ApiResponse<CategoryModelOutput>>(
                $"/categories/{exampleCategory.Id}",
                input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.NotNull(output!.Data);
        Assert.Equal(input.Name, output!.Data.Name);
        Assert.Equal(input.Description, output.Data.Description);
        Assert.Equal(exampleCategory.IsActive, output.Data.IsActive);
        Assert.Equal(exampleCategory.Id, output.Data.Id);

        var dbCategory = await _fixture.Persistence
            .GetById(exampleCategory.Id);

        Assert.NotNull(dbCategory);
        Assert.Equal(input.Name, dbCategory!.Name);
        Assert.Equal(input.Description, dbCategory.Description);
        Assert.Equal(exampleCategory.IsActive, dbCategory.IsActive);
    }

    [Fact(DisplayName = nameof(ErrorWhenNotFound))]
    [Trait("EndToEnd/Api", "Category/Update - Endpoints")]
    public async Task ErrorWhenNotFound()
    {
        var categoriesList = _fixture.GetExampleCategoriesList(15);
        await _fixture.Persistence.InsertList(categoriesList);
        var randomGuid = Guid.NewGuid();
        var input = _fixture.GetExampleInput();

        var (response, output) = await _fixture.ApiClient
            .Put<ProblemDetails>(
                $"/categories/{randomGuid}",
                input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status404NotFound, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal("Not Found", output!.Title);
        Assert.Equal("Not Found", output!.Type);
        Assert.Equal($"Category '{randomGuid}' not found.", output!.Detail);
        Assert.Equal(StatusCodes.Status404NotFound, output!.Status);


        Assert.NotNull(output);

        var dbCategory = await _fixture.Persistence
            .GetById(randomGuid);

        Assert.Null(dbCategory);
    }

    [Theory(DisplayName = nameof(ErrorWhenCantInstantiateAggregate))]
    [Trait("EndToEnd/Api", "Category/Update - Endpoints")]
    [MemberData(
        nameof(UpdateCategoryApiTestDataGenerator.GetInvalidInputs),
        MemberType = typeof(UpdateCategoryApiTestDataGenerator)
    )]
    public async Task ErrorWhenCantInstantiateAggregate(
        UpdateCategoryApiInput input,
        string expectedDetails)
    {
        var categoriesList = _fixture.GetExampleCategoriesList(15);
        await _fixture.Persistence.InsertList(categoriesList);
        var exampleCategory = categoriesList[10];
        var (response, output) = await _fixture.ApiClient
            .Put<ProblemDetails>(
                $"/categories/{exampleCategory.Id}",
                input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status422UnprocessableEntity, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal("One or more validation errors ocurred", output!.Title);
        Assert.Equal("UnprocessableEntity", output!.Type);
        Assert.Equal(expectedDetails, output!.Detail);
        Assert.Equal(StatusCodes.Status422UnprocessableEntity, output!.Status);
    }

    public void Dispose()
        => _fixture.CleanPersistence();
}
