using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Domain.Repositories;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using System.Threading;

namespace MovieStreaming.Catalog.Infra.Data.EF.Repositories;
public class CategoryRepository
    : ICategoryRepository
{
    private readonly AppDbContext _context;
    private DbSet<Category> _categories => _context.Set<Category>();

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Category> Get(Guid id, CancellationToken cancellationToken)
    {
        var category = await _categories.AsNoTracking().FirstOrDefaultAsync(
            x => x.Id == id,
            cancellationToken
        );

        NotFoundException.ThrowIfNull(category, $"Category '{id}' not found.");

        return category!;
    }

    public async Task Insert(Category aggregate, CancellationToken cancellationToken)
    {
        await _categories.AddAsync(aggregate, cancellationToken);
    }

    public async Task<SearchOutput<Category>> Search(SearchInput input, CancellationToken cancellationToken)
    {
        var toSkip = (input.Page - 1) * input.PerPage;

        var query = _categories.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(input.Search))
            query = query.Where(x => x.Name.Contains(input.Search));

        query = AddOrderToQuery(query, input.OrderBy, input.Order);

        var total = await query.CountAsync();
        var items = await query
            .Skip(toSkip)
            .Take(input.PerPage)
            .ToListAsync();

        return new SearchOutput<Category>(input.Page, input.PerPage, items, total);
    }

    public Task Update(Category aggregate, CancellationToken _)
         => Task.FromResult(_categories.Update(aggregate));


    public Task Delete(Category aggregate, CancellationToken _)
        => Task.FromResult(_categories.Remove(aggregate));

    private IQueryable<Category> AddOrderToQuery(
        IQueryable<Category> query,
        string orderProperty,
        ESearchOrder order)
    {
        var orderedQuery = (orderProperty.ToLower(), order) switch
        {
            ("name", ESearchOrder.Asc) => query.OrderBy(x => x.Name)
                .ThenBy(x => x.Id),
            ("name", ESearchOrder.Desc) => query.OrderBy(x => x.Name).OrderByDescending(x => x.Name)
                .ThenByDescending(x => x.Id),
            ("id", ESearchOrder.Asc) => query.OrderBy(x => x.Id),
            ("id", ESearchOrder.Desc) => query.OrderBy(x => x.Id).OrderByDescending(x => x.Id),
            ("createdat", ESearchOrder.Asc) => query.OrderBy(x => x.CreatedAt),
            ("createdat", ESearchOrder.Desc) => query.OrderBy(x => x.CreatedAt).OrderByDescending(x => x.CreatedAt),
            _ => query.OrderBy(x => x.Name)
                .ThenBy(x => x.Id),
        };

        return orderedQuery.ThenBy(x => x.CreatedAt);
    }

    public Task<IReadOnlyList<Guid>> GetIdsListByIds(List<Guid> ids, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
