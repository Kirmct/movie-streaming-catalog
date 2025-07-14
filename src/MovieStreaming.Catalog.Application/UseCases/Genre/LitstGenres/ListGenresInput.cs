using MediatR;
using MovieStreaming.Catalog.Application.Common;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;
public class ListGenresInput
    : PaginatedListInput, IRequest<ListGenresOutput>
{
    public ListGenresInput(
        int page, 
        int perPage, 
        string search, 
        string sort, 
        ESearchOrder dir) 
        : base(page, perPage, search, sort, dir)
    {}
}
