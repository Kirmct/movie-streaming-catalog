using MovieStreaming.Catalog.Domain.Entities;
using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.IntegrationTests.Base;

namespace MovieStreaming.Catalog.IntegrationTests.InfraData.EF.Repositories.CategoryRepository;

[CollectionDefinition(nameof(CategoryRepositoryTestFixture))]
public class CategoryRepositoryTestFixtureCollection 
    : ICollectionFixture<CategoryRepositoryTestFixture>
{}

public class CategoryRepositoryTestFixture
    : BaseFixture
{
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

    public Category GetExampleCategory()
        => new(
            GetValidCategoryName(),
            GetValidCategoryDescription(),
            GetRandomBoolean()
        );

    public List<Category> GetExampleCategoryList(int lenght = 10)
     => Enumerable.Range(1, lenght)
        .Select(_ => GetExampleCategory()).ToList();

    public List<Category> GetExampleCategoryListWithNames(List<string> names)
        => names.Select(name =>
        {
            var category = GetExampleCategory();
            category.Update(name);
            return category;
        }).ToList();

    public List<Category> CloneCategoriesListOrdered(
        List<Category> categoriesList, 
        string orderBy, 
        ESearchOrder order)
    {
        var listClone = new List<Category>(categoriesList);

        var listCloneOrderedEnumerable = (orderBy.ToLower(), order) switch
        {
            ("name", ESearchOrder.Asc) => listClone.OrderBy(x => x.Name)
                .ThenBy(x => x.Id),
            ("name", ESearchOrder.Desc) => listClone.OrderBy(x => x.Name).OrderByDescending(x => x.Name)
                .ThenByDescending(x => x.Id),
            ("id", ESearchOrder.Asc) => listClone.OrderBy(x => x.Id),
            ("id", ESearchOrder.Desc) => listClone.OrderBy(x => x.Id).OrderByDescending(x => x.Id),
            ("createdat", ESearchOrder.Asc) => listClone.OrderBy(x => x.CreatedAt),
            ("createdat", ESearchOrder.Desc) => listClone.OrderBy(x => x.CreatedAt).OrderByDescending(x => x.CreatedAt),
            _ => listClone.OrderBy(x => x.Name)
                .ThenBy(x => x.Id),
        };

        return listCloneOrderedEnumerable.ToList();
    }    
}
