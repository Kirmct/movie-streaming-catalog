using Moq;
using MovieStreaming.Catalog.Application.Exceptions;
using UseCase = MovieStreaming.Catalog.Application.UseCases.Category.GetCategory;

namespace MovieStreaming.Catalog.UnitTests.Application.Category.GetCategory;

[Collection(nameof(GetCategoryTestFixture))]
public class GetCategoryTest
{
    private readonly GetCategoryTestFixture _fixture;

    public GetCategoryTest(GetCategoryTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact(DisplayName = nameof(GetCategory))]
    [Trait("Application", "GetCategory - Use Cases")]
    public async Task GetCategory()
    {
        var respositoryMock = _fixture.GetRepositoryMock();
        var exampleCategory = _fixture.GetExampleCategory();

        respositoryMock.Setup(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>())
        ).ReturnsAsync(exampleCategory);

        var input = new UseCase.GetCategoryInput(exampleCategory.Id);
        var useCase = new UseCase.GetCategory(respositoryMock.Object);

        var output = await useCase.Handle(input, CancellationToken.None);

        respositoryMock.Verify(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);

        Assert.NotNull(output);
        Assert.Equal(exampleCategory.Name, output.Name);
        Assert.Equal(exampleCategory.Description, output.Description);
        Assert.Equal(exampleCategory.IsActive, output.IsActive);
        Assert.True(output.Id == exampleCategory.Id);
        Assert.True(output.CreatedAt == exampleCategory.CreatedAt);
    }

    [Fact(DisplayName = nameof(NotFoundExceptionWhenCategoryDoesntExist))]
    [Trait("Application", "GetCategory - Use Cases")]
    public async Task NotFoundExceptionWhenCategoryDoesntExist()
    {
        var respositoryMock = _fixture.GetRepositoryMock();
        var exampleGuid = Guid.NewGuid();

        respositoryMock.Setup(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>())
        ).ThrowsAsync(
            new NotFoundException($"Category '{exampleGuid}' not found")
        );

        var input = new UseCase.GetCategoryInput(exampleGuid);
        var useCase = new UseCase.GetCategory(respositoryMock.Object);

        var task = async ()
            => await useCase.Handle(input, CancellationToken.None);

        await Assert.ThrowsAsync<NotFoundException>(task);
        respositoryMock.Verify(x => x.Get(
            It.IsAny<Guid>(),
            It.IsAny<CancellationToken>()
        ), Times.Once);
    }
}
