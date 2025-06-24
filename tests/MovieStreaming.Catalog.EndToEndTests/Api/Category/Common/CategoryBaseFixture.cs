using MovieStreaming.Catalog.EndToEndTests.Base;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.Common;
public class CategoryBaseFixture
    : BaseFixture
{
    public CategoryBaseFixture() : base()
    {
        Persistence = new CategoryPersistence(CreateDbContext());
    }

    public CategoryPersistence Persistence { get; set; }

    public string GetValidCategoryName()
    {
        var categoryName = "";
        while (categoryName.Length < 3)
            categoryName = Faker.Commerce.Categories(1)[0];

        if (categoryName.Length > 255)
            categoryName = categoryName.Substring(0, 255);

        return categoryName;
    }

    public string GetValidCategoryDescription()
    {
        var categoryDescription = Faker.Commerce.ProductDescription();

        if (categoryDescription.Length > 10_000)
            categoryDescription = categoryDescription.Substring(0, 255);

        return categoryDescription;
    }

    public bool GetRandomBoolean()
        => new Random().NextDouble() < 0.5;

    public string GetInvalidLongName()
    {
        var invalidName = Faker.Commerce.ProductName();
        while (invalidName.Length <= 255)
            invalidName = $"{invalidName} {Faker.Commerce.ProductDescription()}";

        return invalidName;
    }

    public string GetInvalidToLongDescription()
    {
        var invalidHigherDescription = Faker.Commerce.ProductDescription();
        while (invalidHigherDescription.Length <= 10_000)
            invalidHigherDescription = $"{invalidHigherDescription} {Faker.Commerce.ProductDescription()}";
        
        return invalidHigherDescription;
    }

    public string GetInvalidShortName()
        => Faker.Commerce.ProductName().Substring(0, 1);

    public DomainEntity.Category GetExampleCategory()
        => new DomainEntity.Category(
            GetValidCategoryName(), 
            GetValidCategoryDescription(), 
            GetRandomBoolean());

    public List<DomainEntity.Category> GetExampleCategoriesList(int listLength = 10)
        => Enumerable.Range(1, listLength).Select(
            _ => new DomainEntity.Category(
                GetValidCategoryName(),
                GetValidCategoryDescription(),
                GetRandomBoolean())
            )
        .ToList();

}
