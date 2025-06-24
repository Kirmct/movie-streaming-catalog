namespace MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
public class SearchInput
{
    public SearchInput(
        int page, 
        int perPage, 
        string search, 
        string orderBy, 
        ESearchOrder order)
    {
        Page = page;
        PerPage = perPage;
        Search = search;
        OrderBy = orderBy;
        Order = order;
    }

    public int Page { get; set; }
    public int PerPage { get; set; }
    public string Search { get; set; }
    public string OrderBy { get; set; }
    public ESearchOrder Order { get; set; }
}
