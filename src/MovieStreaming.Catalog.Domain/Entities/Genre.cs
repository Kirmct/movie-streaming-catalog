using MovieStreaming.Catalog.Domain.SeedWork;
using MovieStreaming.Catalog.Domain.Validations;

namespace MovieStreaming.Catalog.Domain.Entities;
public class Genre : AggregateRoot
{
    #region Constructors
    
    public Genre(string name)
    {
        Name = name;
        IsActive = true;
        CreatedAt = DateTime.Now;

        Validate();
    }

    public Genre(string name, bool isActive)
    {
        Name = name;
        IsActive = isActive;
        CreatedAt = DateTime.Now;

        Validate();
    }

    #endregion


    #region Properties
    public string Name { get; private set; }
    public bool IsActive { get; private set; }
    public DateTime CreatedAt { get; private set; }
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

    #endregion

    #region Validation Methods

    private void Validate()
    {
        DomainValidation.NotNullOrEmpty(Name, nameof(Name));
    }

    #endregion
}
