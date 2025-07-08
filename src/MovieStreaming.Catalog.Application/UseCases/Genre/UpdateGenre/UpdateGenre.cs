using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Application.Interfaces;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
using MovieStreaming.Catalog.Application.UseCases.Genre.CreateGenre;
using MovieStreaming.Catalog.Domain.Repositories;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.UpdateGenre;
public class UpdateGenre : IUpdateGenre
{
    private readonly IGenreRepository _genreRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICategoryRepository _categoryRepository;

    public UpdateGenre(
        IGenreRepository genreRepository,
        IUnitOfWork unitOfWork,
        ICategoryRepository categoryRepository)
    {
        _genreRepository = genreRepository;
        _unitOfWork = unitOfWork;
        _categoryRepository = categoryRepository;
    }

    public async Task<GenreModelOutput> Handle(UpdateGenreInput request, CancellationToken cancellationToken)
    {
        var genre = await _genreRepository.Get(request.Id, cancellationToken);

        genre.Update(request.Name);

        if (request.IsActive is not null
            && request.IsActive != genre.IsActive)
        {
            if (request.IsActive.Value)
                genre.Activate();
            else
                genre.Deactivate();
        }

        if (request.CategoriesIds is not null)
        {
            genre.RemoveAllCategories();

            if(request.CategoriesIds.Count > 0)
            {
                await ValidateCategoriesIds(request, cancellationToken);

                request.CategoriesIds?.ForEach(
                    genre.AddCategory
                );
            }            
        }

        await _genreRepository.Update(genre, cancellationToken);
        await _unitOfWork.Commit(cancellationToken);

        return GenreModelOutput.FromGenre(genre);
    }

    private async Task ValidateCategoriesIds(UpdateGenreInput request, CancellationToken cancellationToken)
    {
        var idInPersistence = await _categoryRepository
                .GetIdsListByIds(request.CategoriesIds!, cancellationToken);

        if (idInPersistence.Count < request.CategoriesIds!.Count)
        {
            var notFoundIds = request.CategoriesIds
                .FindAll(x => !idInPersistence.Contains(x)
            );

            var notFoundIdAsString = string.Join(", ", notFoundIds);
            throw new RelatedAggregateException(
                $"Related category Id (or Ids) not found: {notFoundIdAsString}"
            );
        }
    }

}
