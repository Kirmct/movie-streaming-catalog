namespace MovieStreaming.Catalog.IntegrationTests.Aplication.UseCases.Category.CreateCategory;
public class CreateCategoryTestDataGenerator
{
    public static IEnumerable<object[]> GetInvalidInputs(int times = 12)
    {
        var fixture = new CreateCategoryTestFixture();
        var invalidInputs = new List<object[]>();
        var totalInvalidCases = 4;

        for (int i = 0; i < times; i++)
        {
            switch (i % totalInvalidCases)
            {
                case 0:
                    invalidInputs.Add(new object[]
                    {
                        fixture.GetInvalidInputShortName(),
                        "Name should be at least 3 characters long"
                    });
                    break;
                case 1:
                    invalidInputs.Add(new object[]
                    {
                        fixture.GetInvalidInputLongName(),
                        "Name should be less or equal than 255 characters long"
                    });
                    break;
                case 2:
                    invalidInputs.Add(new object[]
                    {
                        fixture.GetInvalidInputDescriptionNull(),
                        "Description should not be null"
                    });
                    break;
                case 3:
                    invalidInputs.Add(new object[]
                    {
                        fixture.GetInvalidInputToLongDescription(),
                        "Description should be less or equal than 10000 characters long"
                    });
                    break;
                default:
                    break;
            }
        }
        return invalidInputs;
    }
}
