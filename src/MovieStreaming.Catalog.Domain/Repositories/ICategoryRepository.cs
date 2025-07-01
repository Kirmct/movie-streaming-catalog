using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Domain.SeedWork;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;

namespace MovieStreaming.Catalog.Domain.Repositories;
public interface ICategoryRepository
    : IGenericRepository<Category>,
    ISearcheableRepository<Category>
{
    Task<IReadOnlyList<Guid>> GetIdsListByIds(List<Guid> ids, CancellationToken cancellationToken);
}
