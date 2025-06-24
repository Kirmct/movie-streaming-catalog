using FluentAssertions;
using MovieStreaming.Catalog.Domain.Exceptions;
using DomainEntity = MovieStreaming.Catalog.Domain.Entities;

namespace MovieStreaming.Catalog.UnitTests.Domain.Entities.Category;
[Collection(nameof(CategoryTestFixture))]
public class CategoryTest
{
    private readonly CategoryTestFixture _categoryTestFixture;

    public CategoryTest(CategoryTestFixture categoryTestFixture)
        => _categoryTestFixture = categoryTestFixture;


    [Fact(DisplayName = nameof(Instantiate))]
    [Trait("Domain", "Category - Aggregates")]
    public void Instantiate()
    {
        //Arrange
        var validCategory = _categoryTestFixture.GetValidCategory();
        var datetimeBefore = DateTime.Now;

        //Act
        var category = new DomainEntity.Category(validCategory.Name, validCategory.Description);
        var datetimeAfter = DateTime.Now.AddSeconds(1);

        //Assert

        //Assert.NotNull(category);
        category.Should().NotBeNull();
        //Assert.Equal(validDate.Name, category.Name);
        category.Name.Should().Be(validCategory.Name);
        //Assert.Equal(validDate.Description, category.Description);
        category.Description.Should().Be(validCategory.Description);
        //Assert.NotEqual(default(Guid), category.Id);
        category.Id.Should().NotBe(default(Guid));
        //Assert.NotEqual(default(DateTime), category.CreatedAt);
        category.CreatedAt.Should().NotBeSameDateAs(default(DateTime));
        //Assert.True(category.CreatedAt > datetimeBefore);
        (category.CreatedAt <= datetimeAfter).Should().BeTrue();
        //Assert.True(category.CreatedAt < datetimeAfter);
        (category.CreatedAt >= datetimeBefore).Should().BeTrue();
        //Assert.True(category.IsActive);
        category.IsActive.Should().BeTrue();
    }

    [Theory(DisplayName = nameof(InstantiateWithIsActive))]
    [Trait("Domain", "Category - Aggregates")]
    [InlineData(true)]
    [InlineData(false)]
    public void InstantiateWithIsActive(bool isActive)
    {
        var validCategory = _categoryTestFixture.GetValidCategory();
        var datetimeBefore = DateTime.Now;

        var category = new DomainEntity.Category(validCategory.Name, validCategory.Description, isActive);
        var datetimeAfter = DateTime.Now.AddSeconds(1);

        category.Should().NotBeNull();
        category.Name.Should().Be(validCategory.Name);
        category.Description.Should().Be(validCategory.Description);
        category.Id.Should().NotBe(default(Guid));
        category.CreatedAt.Should().NotBeSameDateAs(default(DateTime));
        (category.CreatedAt <= datetimeAfter).Should().BeTrue();
        (category.CreatedAt >= datetimeBefore).Should().BeTrue();
        category.IsActive.Should().Be(isActive);
    }

    [Theory(DisplayName = nameof(IntstantiateThrowErrorWhenNameIsEmpty))]
    [Trait("Domain", "Category - Aggregates")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("  ")]
    public void IntstantiateThrowErrorWhenNameIsEmpty(string? name)
    {
        var validCategory = _categoryTestFixture.GetValidCategory();

        Action action =
            () => new DomainEntity.Category(name!, validCategory.Description);

        action.Should()
            .Throw<EntityValidationException>()
            .WithMessage("Name should not be null or empty");

        //var exception = Assert.Throws<EntityValidationException>(action);
        //Assert.Equal("Name should not be empty or null", exception.Message);
    }

    [Fact(DisplayName = nameof(IntstantiateThrowErrorWhenDescriptionIsNull))]
    [Trait("Domain", "Category - Aggregates")]
    public void IntstantiateThrowErrorWhenDescriptionIsNull()
    {
        var validCategory = _categoryTestFixture.GetValidCategory();

        Action action =
            () => new DomainEntity.Category(validCategory.Name, null!);

        action.Should()
           .Throw<EntityValidationException>()
           .WithMessage("Description should not be null");
    }

    [Theory(DisplayName = nameof(IntstantiateThrowErrorWhenNameIsLessThan3Characters))]
    [Trait("Domain", "Category - Aggregates")]
    [InlineData("ab")]
    [InlineData("12")]
    [InlineData("a")]
    public void IntstantiateThrowErrorWhenNameIsLessThan3Characters(string invalidName)
    {
        var validCategory = _categoryTestFixture.GetValidCategory();

        Action action =
            () => new DomainEntity.Category(invalidName, validCategory.Description);

        action.Should()
           .Throw<EntityValidationException>()
           .WithMessage("Name should be at least 3 characters long");
    }

    [Fact(DisplayName = nameof(IntstantiateThrowErrorWhenNameIsGreaterThan255Characters))]
    [Trait("Domain", "Category - Aggregates")]
    public void IntstantiateThrowErrorWhenNameIsGreaterThan255Characters()
    {
        var validCategory = _categoryTestFixture.GetValidCategory();

        var name = string.Join(null, Enumerable.Range(1, 256).Select(_ => "a").ToArray());
        Action action =
            () => new DomainEntity.Category(name, validCategory.Description);

        action.Should()
          .Throw<EntityValidationException>()
          .WithMessage("Name should be less or equal than 255 characters long");
    }

    [Fact(DisplayName = nameof(IntstantiateThrowErrorGreaterDescriptionIsMoreThan10kCharacters))]
    [Trait("Domain", "Category - Aggregates")]
    public void IntstantiateThrowErrorGreaterDescriptionIsMoreThan10kCharacters()
    {
        var validCategory = _categoryTestFixture.GetValidCategory();

        var description = string.Join(null, Enumerable.Range(1, 10001).Select(_ => "a").ToArray());
        Action action =
            () => new DomainEntity.Category(validCategory.Name, description);

        action.Should()
         .Throw<EntityValidationException>()
         .WithMessage("Description should be less or equal than 10000 characters long");
    }

    [Fact(DisplayName = nameof(Activate))]
    [Trait("Domain", "Category - Aggregates")]
    public void Activate()
    {
        var validCategory = _categoryTestFixture.GetValidCategory();

        var category = new DomainEntity.Category(validCategory.Name, validCategory.Description, false);
        category.Activate();

        category.IsActive.Should().BeTrue();
    }

    [Fact(DisplayName = nameof(Deactivate))]
    [Trait("Domain", "Category - Aggregates")]
    public void Deactivate()
    {
        var validCategory = _categoryTestFixture.GetValidCategory();

        var category = new DomainEntity.Category(validCategory.Name, validCategory.Description, true);
        category.Deactivate();

        category.IsActive.Should().BeFalse();
    }

    [Fact(DisplayName = nameof(Update))]
    [Trait("Domain", "Category - Aggregates")]
    public void Update()
    {
        var category = _categoryTestFixture.GetValidCategory();

        var categoryNewValues = _categoryTestFixture.GetValidCategory();

        category.Update(categoryNewValues.Name, categoryNewValues.Description);

        category.Name.Should().Be(categoryNewValues.Name);
        category.Description.Should().Be(categoryNewValues.Description);
    }

    [Fact(DisplayName = nameof(UpdateOnlyName))]
    [Trait("Domain", "Category - Aggregates")]
    public void UpdateOnlyName()
    {
        var category = _categoryTestFixture.GetValidCategory();
        var newName = _categoryTestFixture.GetValidCategoryName();
        var currentDescription = category.Description;

        category.Update(newName);

        category.Name.Should().Be(newName);
        category.Description.Should().Be(currentDescription);
    }

    [Theory(DisplayName = nameof(UpdateThrowErrorWhenNameIsEmpty))]
    [Trait("Domain", "Category - Aggregates")]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("  ")]
    public void UpdateThrowErrorWhenNameIsEmpty(string? name)
    {
        var category = _categoryTestFixture.GetValidCategory();

        Action action =
            () => category.Update(name!);

        var exception = Assert.Throws<EntityValidationException>(action);
        Assert.Equal("Name should not be null or empty", exception.Message);
    }

    [Theory(DisplayName = nameof(UpdateThrowErrorWhenNameIsLessThan3Characters))]
    [Trait("Domain", "Category - Aggregates")]
    [MemberData(nameof(GetNamesWithLessThan3Characters), parameters: 10)]
    public void UpdateThrowErrorWhenNameIsLessThan3Characters(string invalidName)
    {
        var category = _categoryTestFixture.GetValidCategory();

        Action action =
            () => category.Update(invalidName);

        var exception = Assert.Throws<EntityValidationException>(action);
        Assert.Equal("Name should be at least 3 characters long", exception.Message);
    }

    public static IEnumerable<object[]> GetNamesWithLessThan3Characters(int numberOfTests = 6)
    {
        var fixture = new CategoryTestFixture();
        for (int i = 0; i < numberOfTests; i++)
        {
            var isOdd = i % 2 == 1;
            yield return new object[] 
            {
                fixture.GetValidCategoryName().Substring(0, isOdd ? 1 : 2) 
            };
        }
    }

    [Fact(DisplayName = nameof(UpdateThrowErrorWhenNameIsGreaterThan255Characters))]
    [Trait("Domain", "Category - Aggregates")]
    public void UpdateThrowErrorWhenNameIsGreaterThan255Characters()
    {
        var category = _categoryTestFixture.GetValidCategory();

        var invalidName = _categoryTestFixture.Faker.Lorem.Letter(256);

        Action action =
            () => category.Update(invalidName);

        var exception = Assert.Throws<EntityValidationException>(action);
        Assert.Equal("Name should be less or equal than 255 characters long", exception.Message);
    }

    [Fact(DisplayName = nameof(UpdateThrowErrorGreaterDescriptionIsMoreThan10kCharacters))]
    [Trait("Domain", "Category - Aggregates")]
    public void UpdateThrowErrorGreaterDescriptionIsMoreThan10kCharacters()
    {
        var invalidDescription = _categoryTestFixture.Faker.Commerce.ProductDescription();

        while (invalidDescription.Length <= 10_000)
            invalidDescription = $"{invalidDescription} {_categoryTestFixture.Faker.Commerce.ProductDescription()}";

        var category = _categoryTestFixture.GetValidCategory();

        Action action =
            () => category.Update("Category New Name", invalidDescription);

        var exception = Assert.Throws<EntityValidationException>(action);
        Assert.Equal("Description should be less or equal than 10000 characters long", exception.Message);
    }
}
