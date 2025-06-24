namespace MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
public interface ISearcheableRepository<TAggregate> : IRepository
    where TAggregate : AggregateRoot
{
    Task<SearchOutput<TAggregate>> Search(SearchInput input, CancellationToken cancellationToken);
}
