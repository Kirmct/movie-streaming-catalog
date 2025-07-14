using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Infra.Data.EF.Configurations;
using MovieStreaming.Catalog.Infra.Data.EF.Models;

namespace MovieStreaming.Catalog.Infra.Data.EF;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {}

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Genre> Genres => Set<Genre>();

    //relations
    public DbSet<GenresCategories> GenresCategories => Set<GenresCategories>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        //base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration(new GenreConfiguration());

        //relations
        modelBuilder.ApplyConfiguration(new GenresCategoriesConfiguration());
    }
}
