
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
using MovieStreaming.Catalog.Domain.Repositories;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;
public class ListGenres
    : IListGenres
{
    private readonly IGenreRepository _genreRepository;

    public ListGenres(IGenreRepository genreRepository)
        => _genreRepository = genreRepository;    

    public async Task<ListGenresOutput> Handle(
        ListGenresInput request, 
        CancellationToken cancellationToken)
    {
        var searchOutput = await _genreRepository
            .Search(request.ToSearchInput(), cancellationToken);

        return ListGenresOutput.FromSearchOutput(searchOutput);
    }
}
