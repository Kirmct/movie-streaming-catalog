using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieStreaming.Catalog.Infra.Data.EF.Models;

namespace MovieStreaming.Catalog.Infra.Data.EF.Configurations;
public class GenresCategoriesConfiguration
    : IEntityTypeConfiguration<GenresCategories>
{
    public void Configure(EntityTypeBuilder<GenresCategories> builder)
    {
        builder.HasKey(relation =>
            new
            {
                relation.CategoryId,
                relation.GenreId
            }
        );
    }
}
