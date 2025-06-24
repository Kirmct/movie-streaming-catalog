using MediatR;
using MovieStreaming.Catalog.Application.UseCases.Category.Common;

namespace MovieStreaming.Catalog.Application.UseCases.Category.CreateCategory;
public class CreateCategoryInput : IRequest<CategoryModelOutput>
{
    #region Constructors
    public CreateCategoryInput(
        string name,
        string? description = null,
        bool isActive = true)
    {
        Name = name;
        Description = description ?? "";
        IsActive = isActive;
    }
    #endregion


    #region Properties
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsActive { get; set; }
    #endregion
}
