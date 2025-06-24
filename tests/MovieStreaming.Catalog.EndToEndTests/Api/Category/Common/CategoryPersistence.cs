using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Infra.Data.EF;
using DomainEntitiy = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.Common;
public class CategoryPersistence
{
    private readonly AppDbContext _context;

    public CategoryPersistence(AppDbContext context)
        =>  _context = context;    

    public async Task<DomainEntitiy.Category?> GetById(Guid id)
        => await _context
        .Categories
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == id);

    public async Task InsertList(List<DomainEntitiy.Category> categories)
    {
        await _context.Categories.AddRangeAsync(categories);
        await _context.SaveChangesAsync();
    }
}
