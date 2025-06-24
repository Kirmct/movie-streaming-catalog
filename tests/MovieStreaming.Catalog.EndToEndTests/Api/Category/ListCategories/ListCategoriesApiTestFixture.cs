using MovieStreaming.Catalog.Domain.SeedWork.SearcheableRepository;
using MovieStreaming.Catalog.Domain.SeedWork;
using MovieStreaming.Catalog.EndToEndTests.Api.Category.Common;
using DomainEnity = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.ListCategories;

[CollectionDefinition(nameof(ListCategoriesApiTestFixture))]
public class ListCategoriesApiTestFixtureCollection
    : ICollectionFixture<ListCategoriesApiTestFixture>
{ }
public class ListCategoriesApiTestFixture
    : CategoryBaseFixture
{
    public List<DomainEnity.Category> GetExampleCategoryListWithNames(List<string> names)
       => names.Select(name =>
       {
           var category = GetExampleCategory();
           category.Update(name);
           return category;
       }).ToList();

    public List<DomainEnity.Category> CloneCategoriesListOrdered(
       List<DomainEnity.Category> categoriesList,
       string orderBy,
       ESearchOrder order)
    {
        var listClone = new List<DomainEnity.Category>(categoriesList);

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


        return listCloneOrderedEnumerable.ThenBy(x => x.CreatedAt).ToList();
    }
}
