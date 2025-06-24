using Microsoft.AspNetCore.Http;
using MovieStreaming.Catalog.Api.ApiModels.Response;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;
using MovieStreaming.Catalog.Application.UseCases.Category.ListCategories;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.EndToEndTests.Extensions.DateTime;
using MovieStreaming.Catalog.EndToEndTests.Models;
using Newtonsoft.Json;
using System.Net;
using Xunit.Abstractions;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.ListCategories;

[Collection(nameof(ListCategoriesApiTestFixture))]
public class ListCategoriesApiTest
    : IDisposable
{
    private readonly ListCategoriesApiTestFixture _fixture;
    private readonly ITestOutputHelper _output;

    public ListCategoriesApiTest(ListCategoriesApiTestFixture fixture, ITestOutputHelper output)
        => (_fixture, _output) = (fixture, output);

    [Fact(DisplayName = nameof(ListCatetoriesAndTotalByDefault))]
    [Trait("EndToEnd/Api", "Category/List - Endpoints")]
    public async Task ListCatetoriesAndTotalByDefault()
    {
        var defaultPerPage = 15;
        var exampleCategoriesList = _fixture.GetExampleCategoriesList(20);
        await _fixture.Persistence.InsertList(exampleCategoriesList);

        var (response, output) = await _fixture.ApiClient
            .Get<TestApiResponseList<CategoryModelOutput>>(
                $"/categories"
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.NotNull(output!.Data);
        Assert.NotNull(output!.Meta);

        Assert.NotEmpty(output!.Data);
        Assert.Equal(1, output!.Meta.CurrentPage);
        Assert.Equal(defaultPerPage, output!.Meta.PerPage);
        Assert.Equal(exampleCategoriesList.Count, output!.Meta.Total);
        Assert.Equal(defaultPerPage, output!.Data.Count);

        foreach (var outputItem in output!.Data)
        {
            var exampleItem = exampleCategoriesList
                .FirstOrDefault(x => x.Id == outputItem.Id);

            Assert.NotNull(exampleItem);

            Assert.Equal(exampleItem!.Id, outputItem!.Id);
            Assert.Equal(exampleItem.Name, outputItem!.Name);
            Assert.Equal(exampleItem.Description, outputItem.Description);
            Assert.Equal(exampleItem.IsActive, outputItem.IsActive);
            Assert.Equal(exampleItem.CreatedAt.TrimMillisseconds(), outputItem.CreatedAt.TrimMillisseconds());
        }
    }

    [Fact(DisplayName = nameof(ItemsEmptyWhenPersistenceEmpty))]
    [Trait("EndToEnd/Api", "Category/List - Endpoints")]
    public async Task ItemsEmptyWhenPersistenceEmpty()
    {
        var (response, output) = await _fixture.ApiClient
            .Get<TestApiResponseList<CategoryModelOutput>>(
                $"/categories"
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Empty(output!.Data);
        Assert.Equal(0, output!.Meta.Total);
        Assert.Equal(0, output!.Data.Count);
    }

    [Fact(DisplayName = nameof(ListCatetoriesAndTotal))]
    [Trait("EndToEnd/Api", "Category/List - Endpoints")]
    public async Task ListCatetoriesAndTotal()
    {
        var exampleCategoriesList = _fixture.GetExampleCategoriesList(20);
        await _fixture.Persistence.InsertList(exampleCategoriesList);
        var input = new ListCategoriesInput(page: 1, perPage: 5);

        var (response, output) = await _fixture.ApiClient
            .Get<TestApiResponseList<CategoryModelOutput>>(
                $"/categories", input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.NotEmpty(output!.Data);
        Assert.Equal(input.Page, output!.Meta.CurrentPage);
        Assert.Equal(input.PerPage, output!.Meta.PerPage);
        Assert.Equal(exampleCategoriesList.Count, output!.Meta.Total);
        Assert.Equal(input.PerPage, output!.Data.Count);

        foreach (var outputItem in output!.Data)
        {
            var exampleItem = exampleCategoriesList
                .FirstOrDefault(x => x.Id == outputItem.Id);

            Assert.NotNull(exampleItem);

            Assert.Equal(exampleItem!.Id, outputItem!.Id);
            Assert.Equal(exampleItem.Name, outputItem!.Name);
            Assert.Equal(exampleItem.Description, outputItem.Description);
            Assert.Equal(exampleItem.IsActive, outputItem.IsActive);
            Assert.Equal(exampleItem.CreatedAt.TrimMillisseconds(), outputItem.CreatedAt.TrimMillisseconds());
        }
    }

    [Theory(DisplayName = nameof(ListPaginated))]
    [Trait("EndToEnd/Api", "Category/List - Endpoints")]
    [InlineData(10, 1, 5, 5)]
    [InlineData(10, 2, 5, 5)]
    [InlineData(7, 2, 5, 2)]
    [InlineData(7, 3, 5, 0)]
    public async Task ListPaginated(
        int quantityCategoriesToGenerate,
        int page,
        int perPage,
        int expectedQuantityItems
        )
    {
        var exampleCategoriesList = _fixture.GetExampleCategoriesList(quantityCategoriesToGenerate);
        await _fixture.Persistence.InsertList(exampleCategoriesList);
        var input = new ListCategoriesInput(page, perPage);

        var (response, output) = await _fixture.ApiClient
            .Get<TestApiResponseList<CategoryModelOutput>>(
                $"/categories", input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal(input.Page, output!.Meta.CurrentPage);
        Assert.Equal(input.PerPage, output!.Meta.PerPage);
        Assert.Equal(exampleCategoriesList.Count, output!.Meta.Total);
        Assert.Equal(expectedQuantityItems, output!.Data.Count);

        foreach (var outputItem in output!.Data)
        {
            var exampleItem = exampleCategoriesList
                .FirstOrDefault(x => x.Id == outputItem.Id);

            Assert.NotNull(exampleItem);

            Assert.Equal(exampleItem!.Id, outputItem!.Id);
            Assert.Equal(exampleItem.Name, outputItem!.Name);
            Assert.Equal(exampleItem.Description, outputItem.Description);
            Assert.Equal(exampleItem.IsActive, outputItem.IsActive);
            Assert.Equal(exampleItem.CreatedAt.TrimMillisseconds(), outputItem.CreatedAt.TrimMillisseconds());
        }
    }

    [Theory(DisplayName = nameof(SearchByText))]
    [Trait("EndToEnd/Api", "Category/List - Endpoints")]
    [InlineData("Action", 1, 5, 1, 1)]
    [InlineData("Horror", 1, 5, 3, 3)]
    [InlineData("Horror", 2, 5, 0, 3)]
    [InlineData("Sci-fi", 1, 5, 4, 4)]
    [InlineData("Sci-fi", 1, 2, 2, 4)]
    [InlineData("Sci-fi", 2, 3, 1, 4)]
    [InlineData("Comedy", 1, 5, 0, 0)]
    [InlineData("Robots", 1, 5, 2, 2)]
    public async Task SearchByText(
       string search,
        int page,
        int perPage,
        int expectedQuantityItemsReturned,
        int expectedQuantityTotalItems
        )
    {
        var exampleCategoriesList = _fixture.GetExampleCategoryListWithNames(new List<string>()
        {
            "Action",
            "Horror",
            "Horror - Robots",
            "Horror - Based on Real Facts",
            "Drama",
            "Sci-fi IA",
            "Sci-fi Space",
            "Sci-fi Robots",
            "Sci-fi Future",
        });

        await _fixture.Persistence.InsertList(exampleCategoriesList);
        var input = new ListCategoriesInput(page, perPage, search);

        var (response, output) = await _fixture.ApiClient
            .Get<TestApiResponseList<CategoryModelOutput>>(
                $"/categories", input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal(input.Page, output!.Meta.CurrentPage);
        Assert.Equal(input.PerPage, output!.Meta.PerPage);
        Assert.Equal(expectedQuantityTotalItems, output!.Meta.Total);
        Assert.Equal(expectedQuantityItemsReturned, output!.Data.Count);

        foreach (var outputItem in output!.Data)
        {
            var exampleItem = exampleCategoriesList
                .FirstOrDefault(x => x.Id == outputItem.Id);

            Assert.NotNull(exampleItem);

            Assert.Equal(exampleItem!.Id, outputItem!.Id);
            Assert.Equal(exampleItem.Name, outputItem!.Name);
            Assert.Equal(exampleItem.Description, outputItem.Description);
            Assert.Equal(exampleItem.IsActive, outputItem.IsActive);
            Assert.Equal(exampleItem.CreatedAt.TrimMillisseconds(), outputItem.CreatedAt.TrimMillisseconds());
        }
    }

    [Theory(DisplayName = nameof(ListOrdered))]
    [Trait("EndToEnd/Api", "Category/List - Endpoints")]
    [InlineData("name", "asc")]
    [InlineData("name", "desc")]
    [InlineData("id", "asc")]
    [InlineData("id", "desc")]
    [InlineData("", "desc")]
    public async Task ListOrdered(
         string orderBy,
         string order
        )
    {
        var exampleCategoriesList = _fixture.GetExampleCategoriesList(10);
        await _fixture.Persistence.InsertList(exampleCategoriesList);

        var searchOrder = order.ToLower() == "asc" ? ESearchOrder.Asc : ESearchOrder.Desc;
        var input = new ListCategoriesInput(1, 20, "", orderBy, searchOrder);

        var (response, output) = await _fixture.ApiClient
            .Get<TestApiResponseList<CategoryModelOutput>>(
                $"/categories", input
            );

        var expectedOrderedList = _fixture.CloneCategoriesListOrdered(
            exampleCategoriesList,
            orderBy,
            searchOrder
        );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal(input.Page, output!.Meta.CurrentPage);
        Assert.Equal(input.PerPage, output!.Meta.PerPage);
        Assert.Equal(exampleCategoriesList.Count, output!.Meta.Total);
        Assert.Equal(exampleCategoriesList.Count, output!.Data.Count);

        //example of debuging
        var count = 0;
        var expectedArr = expectedOrderedList.Select(x => $"{++count} {x.Name} {x.CreatedAt} {JsonConvert.SerializeObject(x)}");

        count = 0;
        var outputArr = output.Data.Select(x => $"{++count} {x.Name} {x.CreatedAt} {JsonConvert.SerializeObject(x)}");

        _output.WriteLine("Expecteds...");
        _output.WriteLine(string.Join('\n', expectedArr));

        _output.WriteLine("Outputs...");
        _output.WriteLine(string.Join('\n', outputArr));

        for (int i = 0; i < expectedOrderedList.Count; i++)
        {
            var expectedItem = expectedOrderedList[i];
            var outputItem = output.Data[i];

            Assert.NotNull(expectedItem);
            Assert.Equal(expectedItem.Id, outputItem.Id);
            Assert.Equal(expectedItem.Name, outputItem.Name);
            Assert.Equal(expectedItem.Description, outputItem.Description);
            Assert.Equal(expectedItem.IsActive, outputItem.IsActive);
            Assert.Equal(expectedItem.CreatedAt.TrimMillisseconds(), outputItem.CreatedAt.TrimMillisseconds());
        }
    }


    [Theory(DisplayName = nameof(ListOrderedDates))]
    [Trait("EndToEnd/Api", "Category/List - Endpoints")]
    [InlineData("createdat", "asc")]
    [InlineData("createdat", "desc")]
    public async Task ListOrderedDates(
         string orderBy,
         string order
        )
    {
        var exampleCategoriesList = _fixture.GetExampleCategoriesList(10);
        await _fixture.Persistence.InsertList(exampleCategoriesList);

        var searchOrder = order.ToLower() == "asc" ? ESearchOrder.Asc : ESearchOrder.Desc;
        var input = new ListCategoriesInput(1, 20, "", orderBy, searchOrder);

        var (response, output) = await _fixture.ApiClient
            .Get<TestApiResponseList<CategoryModelOutput>>(
                $"/categories", input
            );

        Assert.NotNull(response);
        Assert.Equal((HttpStatusCode)StatusCodes.Status200OK, response!.StatusCode);

        Assert.NotNull(output);
        Assert.Equal(input.Page, output!.Meta!.CurrentPage);
        Assert.Equal(input.PerPage, output!.Meta.PerPage);
        Assert.Equal(exampleCategoriesList.Count, output!.Meta.Total);
        Assert.Equal(exampleCategoriesList.Count, output!.Data!.Count);

        DateTime? lastItemDate = null;

        foreach (var outputItem in output!.Data)
        {
            var exampleItem = exampleCategoriesList
                .FirstOrDefault(x => x.Id == outputItem.Id);

            Assert.NotNull(exampleItem);

            Assert.Equal(exampleItem!.Id, outputItem!.Id);
            Assert.Equal(exampleItem.Name, outputItem!.Name);
            Assert.Equal(exampleItem.Description, outputItem.Description);
            Assert.Equal(exampleItem.IsActive, outputItem.IsActive);
            Assert.Equal(exampleItem.CreatedAt.TrimMillisseconds(), outputItem.CreatedAt.TrimMillisseconds());

            if (lastItemDate != null)
            {
                if (order == "asc")
                    Assert.True(outputItem.CreatedAt >= lastItemDate);
                else
                    Assert.True(outputItem.CreatedAt <= lastItemDate);

                lastItemDate = outputItem.CreatedAt;
            }
        }
    }

    public void Dispose()
        => _fixture.CleanPersistence();
}
