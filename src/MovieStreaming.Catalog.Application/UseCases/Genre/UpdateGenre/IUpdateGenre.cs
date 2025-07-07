using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.UpdateGenre;
public interface IUpdateGenre 
    : IRequestHandler<UpdateGenreInput, GenreModelOutput>
{
}
