using MediatR;

namespace MovieStreaming.Catalog.Application.UseCases.Genre.LitstGenres;
internal interface IListGenres
    : IRequestHandler<ListGenresInput, ListGenresOutput>
{
}
