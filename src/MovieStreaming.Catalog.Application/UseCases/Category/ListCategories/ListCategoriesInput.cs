using MediatR;
using MovieStreaming.Catalog.Application.Common;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.Application.UseCases.Category.ListCategories;
public class ListCategoriesInput : PaginatedListInput, IRequest<ListCategoriesOutput>
{
    public ListCategoriesInput(
        int page = 1, 
        int perPage = 15, 
        string search = "", 
        string sort = "", 
        ESearchOrder dir = ESearchOrder.Asc) : base(page, perPage, search, sort, dir)
    {}

    public ListCategoriesInput() 
        : base(1, 15, "", "", ESearchOrder.Asc)
    { }
}
