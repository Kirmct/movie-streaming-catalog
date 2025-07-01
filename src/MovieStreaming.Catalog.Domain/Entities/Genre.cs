using MovieStreaming.Catalog.Domain.SeedWork;
using MovieStreaming.Catalog.Domain.Validations;

namespace MovieStreaming.Catalog.Domain.Entities;
public class Genre 
    : AggregateRoot
{
    #region Constructors
    
    public Genre(string name)
        : base()
    {
        Name = name;
        IsActive = true;
        CreatedAt = DateTime.Now;
        _categories = new List<Guid>();

        Validate();
    }

    public Genre(string name, bool isActive)
        : base()
    {
        Name = name;
        IsActive = isActive;
        CreatedAt = DateTime.Now;
        _categories = new List<Guid>();

        Validate();
    }

    #endregion

    #region Properties

    private List<Guid> _categories;

    public string Name { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public IReadOnlyList<Guid> Categories 
        => _categories.AsReadOnly();

    #endregion

    #region Methods

    public void Activate()
    {
        IsActive = true;
        Validate();
    }

    public void Deactivate()
    {
        IsActive = false;
        Validate();
    }

    public void Update(string name)
    {
        Name = name;
        Validate();
    }

    public void AddCategory(Guid categoryId)
    {
        _categories.Add(categoryId);
        Validate();
    }

    public void RemoveCategory(Guid categoryId) 
    {
        _categories.Remove(categoryId);
        Validate();
    }

    public void RemoveAllCategories()
    {
        _categories.Clear();
        Validate();
    }
    #endregion

    #region Validation Methods

    private void Validate()
    {
        DomainValidation.NotNullOrEmpty(Name, nameof(Name));
    }

    #endregion
}
