using MediatR;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.DeleteGenre;
public interface IDeleteGenre
    : IRequestHandler<DeleteGenreInput>
{
}
