using MovieStreaming.Catalog.Application.UseCases.Category.UpdateCategory;
using MovieStreaming.Catalog.UnitTests.Application.Category.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Category.UpdateCategory;

[CollectionDefinition(nameof(UpdateCategoryTestFixture))]
public class UpdateCategoryFixtureCollection : ICollectionFixture<UpdateCategoryTestFixture> { }

public class UpdateCategoryTestFixture : CategoryUseCaseBaseFixture
{
    public UpdateCategoryTestFixture() : base()
    { }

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
