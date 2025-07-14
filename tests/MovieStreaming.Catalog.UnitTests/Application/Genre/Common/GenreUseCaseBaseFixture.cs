using Moq;
using MovieStreaming.Catalog.Application.Interfaces;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;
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

    public DomainEntity.Genre GetExampleGenre(
        bool? isActive = null, 
        List<Guid>? categoriesIds = null)
    {
        var genre = new DomainEntity.Genre(
            GetValidGenreName(),
            isActive ?? GetRandomBoolean()
        );

        categoriesIds?.ForEach(
            genre.AddCategory
        );

        return genre;
    }
         

    public List<Guid> GetRandomIdsList(int? count = null)
        => Enumerable.Range(1, count ?? (new Random().Next(1, 10)))
            .Select(_ => Guid.NewGuid())
            .ToList();

    public List<DomainEntity.Genre> GetExampleGenresList(
        int count = 10)
        =>  Enumerable.Range(1, count).Select(_ =>
            {
                var genre = new DomainEntity.Genre(
                    GetValidGenreName(),
                    GetRandomBoolean()
                );
                GetRandomIdsList()
                    .ForEach(genre.AddCategory);

                return genre;
            }).ToList();
}
