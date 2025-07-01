using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Genre.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.CreateGenre;
public interface ICreateGenre
    : IRequestHandler<CreateGenreInput, GenreModelOutput>
{
}
