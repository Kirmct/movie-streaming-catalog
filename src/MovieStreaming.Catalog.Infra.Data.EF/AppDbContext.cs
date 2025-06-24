using Microsoft.EntityFrameworkCore;
using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Infra.Data.EF.Configurations;
using System.Reflection;

namespace MovieStreaming.Catalog.Infra.Data.EF;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {}

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        //base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfiguration(new CategoryConfiguration());
    }
}
