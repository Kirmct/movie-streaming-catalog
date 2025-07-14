using MediatR;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.Application.Common;
public abstract class PaginatedListInput
{
    public PaginatedListInput(
        int page, 
        int perPage, 
        string search, 
        string sort, 
        ESearchOrder dir)
    {
        Page = page;
        PerPage = perPage;
        Search = search;
        Sort = sort;
        Dir = dir;
    }

    public int Page { get; set; }
    public int PerPage { get; set; }
    public string Search { get; set; }
    public string Sort { get; set; }
    public ESearchOrder Dir { get; set; }

    public SearchInput ToSearchInput()
        => new SearchInput(Page,PerPage, Search,Sort, Dir);
}
