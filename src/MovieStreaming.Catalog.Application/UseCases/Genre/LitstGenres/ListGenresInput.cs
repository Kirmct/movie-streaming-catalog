using MediatR;
using MovieStreaming.Catalog.Application.Common;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;
public class ListGenresInput
    : PaginatedListInput, IRequest<ListGenresOutput>
{
    public ListGenresInput(
        int page = 1, 
        int perPage = 15, 
        string search = "", 
        string sort = "", 
        ESearchOrder dir = ESearchOrder.Asc) 
        : base(page, perPage, search, sort, dir)
    {}
}
