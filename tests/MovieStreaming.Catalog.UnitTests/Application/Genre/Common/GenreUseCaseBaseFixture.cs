using Moq;
using MovieStreaming.Catalog.Application.Interfaces;
using DomainEntity =  MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Domain.Repositories;
using MovieStreaming.Catalog.UnitTests.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Genre.Common;
public class GenreUseCaseBaseFixture
    : BaseFixture
{
    public Mock<IGenreRepository> GetGenreRepositoryMock()
        => new();

    public Mock<IUnitOfWork> GetUnitOfWorkMock()
        => new();

    public Mock<ICategoryRepository> GetCategoryRepositoryMock()
        => new();

    public string GetValidGenreName()
        => Faker.Commerce.Categories(1)[0];

    public DomainEntity.Genre GetExampleGenre(bool? isActive = null)
        => new(
            GetValidGenreName(),
            isActive ?? GetRandomBoolean()
        );
}
