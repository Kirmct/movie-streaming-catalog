using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Category.GetCategory;
public interface IGetCategory : IRequestHandler<GetCategoryInput, CategoryModelOutput>
{
}
