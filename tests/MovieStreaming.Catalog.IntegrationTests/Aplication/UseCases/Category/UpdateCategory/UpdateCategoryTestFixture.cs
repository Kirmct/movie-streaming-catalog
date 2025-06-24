using MovieStreaming.Catalog.Application.UseCases.Category.UpdateCategory;
using MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.Common;

namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.UpdateCategory;

[CollectionDefinition(nameof(UpdateCategoryTestFixture))]
public class UpdateCategoryTestFixtureCollection
    : ICollectionFixture<UpdateCategoryTestFixture>
{ }

public class UpdateCategoryTestFixture
    : CategoryUseCasesBaseFixture
{
    public UpdateCategoryInput GetValidInput(Guid? id = null)
        => new UpdateCategoryInput(
                id ?? Guid.NewGuid(),
                GetValidCategoryName(),
                GetValidCategoryDescription(),
                GetRandomBoolean()
        );

    public UpdateCategoryInput GetInvalidInputShortName()
    {
        var invalidInputShortName = GetValidInput();
        invalidInputShortName.Name = invalidInputShortName.Name.Substring(0, 1);
        return invalidInputShortName;
    }

    public UpdateCategoryInput GetInvalidInputLongName()
    {
        var invalidInputHigherName = GetValidInput();
        var invalidName = Faker.Commerce.ProductName();
        while (invalidName.Length <= 255)
            invalidName = $"{invalidName} {Faker.Commerce.ProductDescription()}";

        invalidInputHigherName.Name = invalidName;

        return invalidInputHigherName;
    }

    public UpdateCategoryInput GetInvalidInputToLongDescription()
    {
        var invalidInputHigherDescription = GetValidInput();
        var invalidHigherDescription = Faker.Commerce.ProductDescription();
        while (invalidHigherDescription.Length <= 10_000)
            invalidHigherDescription = $"{invalidHigherDescription} {Faker.Commerce.ProductDescription()}";

        invalidInputHigherDescription.Description = invalidHigherDescription;

        return invalidInputHigherDescription;
    }
}
