using MovieStreaming.Catalog.Application.Interfaces;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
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
            if(request.IsActive.Value)
                genre.Activate();
            else
                genre.Deactivate();
        }
        await _genreRepository.Update(genre, cancellationToken);

        await _unitOfWork.Commit(cancellationToken);
        return GenreModelOutput.FromGenre(genre);
    }
}
