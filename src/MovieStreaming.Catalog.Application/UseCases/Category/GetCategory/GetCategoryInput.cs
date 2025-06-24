using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Category.GetCategory;
public class GetCategoryInput : IRequest<CategoryModelOutput>
{
    public GetCategoryInput(Guid id)
    {
        Id = id;
    }

    public Guid Id { get; set; }
}
