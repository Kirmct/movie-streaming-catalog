using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Application.Exceptions;
using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Domain.Repositories;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.Infra.Data.EF.Models;

namespace MovieStreaming.Catalog.Infra.Data.EF.Repositories;
public class GenreRepository
    : IGenreRepository
{
    private readonly AppDbContext _context;
    private DbSet<Genre> _genres 
        => _context.Set<Genre>();
    private DbSet<GenresCategories> _genresCategories 
        => _context.Set<GenresCategories>();

    public GenreRepository(AppDbContext context)
    {
        _context = context;
    }
    public async Task<Genre> Get(Guid id, CancellationToken cancellationToken)
    {
        var genre = await _genres
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        NotFoundException.ThrowIfNull(genre, $"Genre '{id}' not found.");

        var categoriesIds = await _genresCategories
            .Where(x => x.GenreId == genre!.Id)
            .Select(x => x.CategoryId)
            .ToListAsync(cancellationToken);

        categoriesIds?.ForEach(genre!.AddCategory);

        return genre!;
    }
    public Task<SearchOutput<Genre>> Search(SearchInput input, CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
    public async Task Insert(Genre aggregate, CancellationToken cancellationToken)
    {
        await _genres.AddAsync(aggregate);
        if (aggregate.Categories.Count > 0)
        {
            var relations = aggregate.Categories.Select(
                categoryId => new GenresCategories(categoryId, aggregate.Id)
            );
            await _genresCategories.AddRangeAsync(relations, cancellationToken);
        }
    }    

    public async Task Update(Genre aggregate, CancellationToken cancellationToken)
    {
        _genres.Update(aggregate);
        _genresCategories.RemoveRange(
            _genresCategories.Where(x => x.GenreId == aggregate.Id)
        );
        if (aggregate.Categories.Count > 0)
        {
            var relations = aggregate.Categories.Select(
                categoryId => new GenresCategories(categoryId, aggregate.Id)
            );
            await _genresCategories.AddRangeAsync(relations, cancellationToken);
        }
    }

    public Task Delete(Genre aggregate, CancellationToken cancellationToken)
    {
        _genresCategories.RemoveRange(
            _genresCategories.Where(x => x.GenreId == aggregate.Id)
        );

        _genres.Remove(aggregate);
        return Task.CompletedTask;
    }
}
