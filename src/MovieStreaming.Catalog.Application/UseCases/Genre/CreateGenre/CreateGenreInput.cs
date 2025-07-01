using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.CreateGenre;
public class CreateGenreInput : IRequest<GenreModelOutput>
{
    public CreateGenreInput(
        string name, 
        bool isActive,
        List<Guid>? categoriesIds = null)
    {
        Name = name;
        IsActive = isActive;
        CategoriesIds = categoriesIds;
    }

    public string Name { get; set; }
    public bool IsActive { get; set; }
    public List<Guid>? CategoriesIds { get; set; }
}
