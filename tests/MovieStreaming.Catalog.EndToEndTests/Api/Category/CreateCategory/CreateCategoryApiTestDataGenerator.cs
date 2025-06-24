namespace MovieStreaming.Catalog.EndToEndTests.Api.Category.CreateCategory;
public class CreateCategoryApiTestDataGenerator
{
    public static IEnumerable<object[]> GetInvalidInputs()
    {
        var fixture = new CreateCategoryApiTestFixture();
        var invalidInputs = new List<object[]>();
        var totalInvalidCases = 3;

        for (int i = 0; i < totalInvalidCases; i++)
        {
            switch (i % totalInvalidCases)
            {
                case 0:
                    var input1 = fixture.GetExampleInput();
                    input1.Name = fixture.GetInvalidShortName();
                    invalidInputs.Add(new object[]
                    {
                        input1,
                        "Name should be at least 3 characters long"
                    });
                    break;
                case 1:
                    var input2 = fixture.GetExampleInput();
                    input2.Name = fixture.GetInvalidLongName();
                    invalidInputs.Add(new object[]
                    {
                        input2,
                        "Name should be less or equal than 255 characters long"
                    });
                    break;               
                case 2:
                    var input3 = fixture.GetExampleInput();
                    input3.Description = fixture.GetInvalidToLongDescription();
                    invalidInputs.Add(new object[]
                    {
                        input3,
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
