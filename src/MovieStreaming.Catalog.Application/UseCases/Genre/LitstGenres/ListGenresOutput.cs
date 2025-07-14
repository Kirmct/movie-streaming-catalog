using MovieStreaming.Catalog.Application.Common;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;
public class ListGenresOutput
   : PaginatedListOutput<GenreModelOutput>
{
    public ListGenresOutput(
        int page, 
        int perPage, 
        int total, 
        IReadOnlyList<GenreModelOutput> items) 
        : base(page, perPage, total, items)
    {}

    public static ListGenresOutput FromSearchOutput(
        SearchOutput<DomainEntity.Genre> searchOutput)
        =>  new ListGenresOutput(
        searchOutput.CurrentPage,
        searchOutput.PerPage,
            searchOutput.Total,
            searchOutput.Items
                .Select(GenreModelOutput.FromGenre)
                .ToList()
        );    
}
