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
    public async Task<SearchOutput<Genre>> Search(SearchInput input, CancellationToken cancellationToken)
    {
        var toSkipt = (input.Page - 1) * input.PerPage;
        var query = _genres.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(input.Search))
            query = query.Where(g => g.Name.Contains(input.Search));

        var total = await query.CountAsync();

        var genres = await query
            .Skip(toSkipt).Take(input.PerPage).ToListAsync();
                
        var genresId = genres
            .Select(g => g.Id).ToList();

        var relations = await _genresCategories
            .Where(r => genresId.Contains(r.GenreId)
        ).ToListAsync();

        var relationsByGenreIdGroup = relations.GroupBy(x => x.GenreId).ToList();
        relationsByGenreIdGroup.ForEach(relationGroup =>
        {
            var genre = genres.Find(g => g.Id == relationGroup.Key);
            if (genre is null)
                return;
            relationGroup.ToList().ForEach(relation =>
                {
                    genre.AddCategory(relation.CategoryId);
                }
            );
        });
        return new SearchOutput<Genre>(
            input.Page, 
            input.PerPage, 
            genres,
            total);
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
