using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Application.Interfaces;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
using MovieStreaming.Catalog.Domain.Repositories;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.CreateGenre;
public class CreateGenre : ICreateGenre
{
    private readonly IGenreRepository _genreRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICategoryRepository _categoryRepository;

    public CreateGenre(
        IGenreRepository genreRepository, 
        IUnitOfWork unitOfWork,
        ICategoryRepository categoryRepository)
    {
        _genreRepository = genreRepository;
        _unitOfWork = unitOfWork;
        _categoryRepository = categoryRepository;
    }

    public async Task<GenreModelOutput> Handle(CreateGenreInput request, CancellationToken cancellationToken)
    {
        var genre = new DomainEntity.Genre(
            request.Name, 
            request.IsActive
        );

        if ((request.CategoriesIds?.Count ?? 0) > 0)
        {
            await ValidateCategoriesIds(request, cancellationToken);

            request.CategoriesIds?.ForEach(
                categorieId => genre.AddCategory(categorieId)
            );
        }

        await _genreRepository.Insert(genre, cancellationToken);
        await _unitOfWork.Commit(cancellationToken);

        return GenreModelOutput.FromGenre(genre);
    }

    private async Task ValidateCategoriesIds(CreateGenreInput request, CancellationToken cancellationToken)
    {
        var idInPersistence = await _categoryRepository
                .GetIdsListByIds(request.CategoriesIds!, cancellationToken);

        if (idInPersistence.Count < request.CategoriesIds!.Count)
        {
            var notFoundIds = request.CategoriesIds
                .FindAll(x => !idInPersistence.Contains(x)
            );

            var notFoundIdAsString = string.Join(',', notFoundIds);
            throw new RelatedAggregateException(
                $"Related category Id (or Ids) not found: {notFoundIdAsString}"
            );
        }
    }
}
