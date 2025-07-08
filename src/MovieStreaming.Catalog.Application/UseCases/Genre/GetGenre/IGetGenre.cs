using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.GetGenre;
public interface IGetGenre
    : IRequestHandler<GetGenreInput, GenreModelOutput>
{
}
