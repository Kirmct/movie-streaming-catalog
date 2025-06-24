using DomainEntities = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.Application.UseCases.Category.Common;
public class CategoryModelOutput
{
    #region Constructors

    public CategoryModelOutput(
        Guid id,
        string name,
        string description,
        bool isActive,
        DateTime createdAt
        )
    {
        Id = id;
        Name = name;
        Description = description;
        IsActive = isActive;
        CreatedAt = createdAt;
    }

    #endregion


    #region Properties

    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    #endregion

    #region Operators

    public static implicit operator CategoryModelOutput(DomainEntities.Category category)
        => new CategoryModelOutput(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.CreatedAt
        );
    #endregion

    public static CategoryModelOutput FromCategory(DomainEntities.Category category)
        => new CategoryModelOutput(
            category.Id,
            category.Name,
            category.Description,
            category.IsActive,
            category.CreatedAt
        );
}
