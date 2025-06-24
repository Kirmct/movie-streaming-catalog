using MovieStreaming.Catalog.Application.UseCases.Category.CreateCategory;
using MovieStreaming.Catalog.UnitTests.Application.Category.Common;

namespace MovieStreaming.Catalog.UnitTests.Application.Category.CreateCategory;

[CollectionDefinition(nameof(CreateCategoryTestFixture))]
public class CreateCategoryTestFixtureCollection : ICollectionFixture<CreateCategoryTestFixture>
{ }

public class CreateCategoryTestFixture : CategoryUseCaseBaseFixture
{

    public CreateCategoryTestFixture()
        : base()
    { }

    public CreateCategoryInput GetInput()
        => new(
            GetValidCategoryName(),
            GetValidCategoryDescription(),
            GetRandomBoolean()
        );

    public CreateCategoryInput GetInvalidInputShortName()
    {
        var invalidInputShortName = GetInput();
        invalidInputShortName.Name = invalidInputShortName.Name.Substring(0, 1);
        return invalidInputShortName;
    }

    public CreateCategoryInput GetInvalidInputLongName()
    {
        var invalidInputHigherName = GetInput();
        var invalidName = Faker.Commerce.ProductName();
        while (invalidName.Length <= 255)
            invalidName = $"{invalidName} {Faker.Commerce.ProductDescription()}";

        invalidInputHigherName.Name = invalidName;

        return invalidInputHigherName;
    }

    public CreateCategoryInput GetInvalidInputDescriptionNull()
    {
        var invalidInputDescriptionNull = GetInput();
        invalidInputDescriptionNull.Description = null!;

        return invalidInputDescriptionNull;
    }

    public CreateCategoryInput GetInvalidInputToLongDescription()
    {
        var invalidInputHigherDescription = GetInput();
        var invalidHigherDescription = Faker.Commerce.ProductDescription();
        while (invalidHigherDescription.Length <= 10_000)
            invalidHigherDescription = $"{invalidHigherDescription} {Faker.Commerce.ProductDescription()}";

        invalidInputHigherDescription.Description = invalidHigherDescription;

        return invalidInputHigherDescription;
    }
}
