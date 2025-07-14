using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Domain.SeedWork;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.Domain.Repositories;
public interface IGenreRepository
    : IGenericRepository<Genre>,
    ISearcheableRepository<Genre>
{
}
