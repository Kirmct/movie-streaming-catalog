using MovieStreaming.Catalog.Application.Common;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.Application.UseCases.Category.ListCategories;
public class ListCategoriesOutput : PaginatedListOutput<CategoryModelOutput>
{
    public ListCategoriesOutput(
        int page, 
        int perPage, 
        int total, 
        IReadOnlyList<CategoryModelOutput> items) 
        : base(page, perPage, total, items)
    {}

    public static ListCategoriesOutput FromSearchOutput(
        SearchOutput<DomainEntity.Category> searchOutput) 
        => new ListCategoriesOutput(searchOutput.CurrentPage,
            searchOutput.PerPage,
            searchOutput.Total,
            searchOutput.Items.Select(CategoryModelOutput.FromCategory).ToList()
        );
}
