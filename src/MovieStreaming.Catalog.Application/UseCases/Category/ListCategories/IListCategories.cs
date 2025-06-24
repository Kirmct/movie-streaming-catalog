using MediatR;

namespace MovieStreaming.Catalog.Application.UseCases.Category.ListCategories;
public interface IListCategories 
    : IRequestHandler<ListCategoriesInput, ListCategoriesOutput>
{
}
