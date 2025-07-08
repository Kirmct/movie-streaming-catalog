using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.GetGenre;
public class GetGenreInput
    : IRequest<GenreModelOutput>
{
    public GetGenreInput(Guid id)
        => Id = id;    

    public Guid Id { get; set; }
}
