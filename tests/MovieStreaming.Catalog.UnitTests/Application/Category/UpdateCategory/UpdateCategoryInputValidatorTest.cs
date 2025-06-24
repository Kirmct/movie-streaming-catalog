using MovieStreaming.Catalog.Application.UseCases.Category.UpdateCategory;

namespace MovieStreaming.Catalog.UnitTests.Application.Category.UpdateCategory;

[Collection(nameof(UpdateCategoryTestFixture))]
public class UpdateCategoryInputValidatorTest
{
    private readonly UpdateCategoryTestFixture _fixture;

    public UpdateCategoryInputValidatorTest(UpdateCategoryTestFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact(DisplayName = nameof(ValidateWhenValid))]
    [Trait("Application", "UpdateCategoryInputValidator - Use Cases")]
    public void ValidateWhenValid()
    {
        var input = _fixture.GetValidInput();
        var validator = new UpdateCategoryInputValidator();

        var validateResult = validator.Validate(input);

        Assert.NotNull(validateResult);
        Assert.True(validateResult.IsValid);
        Assert.Empty(validateResult.Errors);
    }

    [Fact(DisplayName = nameof(DontValidateWhenEmptyGuid))]
    [Trait("Application", "UpdateCategoryInputValidator - Use Cases")]
    public void DontValidateWhenEmptyGuid()
    {
        var input = _fixture.GetValidInput(Guid.Empty);
        var validator = new UpdateCategoryInputValidator();

        var validateResult = validator.Validate(input);

        Assert.NotNull(validateResult);
        Assert.False(validateResult.IsValid);
        Assert.NotEmpty(validateResult.Errors);
        Assert.Equal("'Id' must not be empty.", validateResult.Errors[0].ErrorMessage);
    }
}
