using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Category.UpdateCategory;
public interface ICategoryUpdate : IRequestHandler<UpdateCategoryInput, CategoryModelOutput>
{
}
