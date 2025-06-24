using MediatR;

namespace MovieStreaming.Catalog.Application.UseCases.Category.DeleteCategory;
public interface IDeleteCategory : IRequestHandler<DeleteCategoryInput>
{
}
