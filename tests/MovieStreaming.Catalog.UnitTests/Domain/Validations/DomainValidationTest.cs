using Bogus;
using FluentAssertions;
using MovieStreaming.Catalog.Domain.Exceptions;
using MovieStreaming.Catalog.Domain.Validations;
using System.ComponentModel.DataAnnotations;

namespace MovieStreaming.Catalog.UnitTests.Domain.Validations;
public class DomainValidationTest
{
    private Faker Faker {  get; set; } = new Faker();

    [Fact(DisplayName = nameof(NotNullOk))]
    [Trait("Domain", "DomainValidation - Validation")]
    public void NotNullOk()
    {
        var value = Faker.Commerce.ProductName();
        Action action = 
            () => DomainValidation.NotNull(value, "FildName");

        action.Should().NotThrow();
    }

    [Fact(DisplayName = nameof(NotNullThrowWhenNull))]
    [Trait("Domain", "DomainValidation - Validation")]
    public void NotNullThrowWhenNull()
    {
        string? value = null;
        Action action =
            () => DomainValidation.NotNull(value, "FildName");

        action.Should()
            .Throw<EntityValidationException>()
            .WithMessage("FildName should not be null");
    }

    [Theory(DisplayName = nameof(NotNullOrEmptyThrowWhenEmpty))]
    [Trait("Domain", "DomainValidation - Validation")]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void NotNullOrEmptyThrowWhenEmpty(string target)
    {
        Action action =
            () => DomainValidation.NotNullOrEmpty(target, "FildName");

        action.Should()
            .Throw<EntityValidationException>()
            .WithMessage("FildName should not be null or empty");
    }

    [Fact(DisplayName = nameof(NotNullOrEmptyOk))]
    [Trait("Domain", "DomainValidation - Validation")]
    public void NotNullOrEmptyOk()
    {
        string target = Faker.Commerce.ProductName();
        Action action =
            () => DomainValidation.NotNullOrEmpty(target, "FildName");

        action.Should()
            .NotThrow<EntityValidationException>();
    }

    [Theory(DisplayName = nameof(MinLengthThrowWhenLess))]
    [Trait("Domain", "DomainValidation - Validation")]
    [MemberData(nameof(GetValuesSmallerThanMin), parameters: 3)]
    public void MinLengthThrowWhenLess(string target, int minLength)
    {
        Action action =
            () => DomainValidation.MinLength(target, minLength, "FildName");

        action.Should()
            .Throw<EntityValidationException>()
            .WithMessage($"FildName should be at least {minLength} characters long");
    }

    private static IEnumerable<object[]> GetValuesSmallerThanMin(
        int numberOfTests = 5)
    {
        var faker = new Faker();
        for (int i = 0; i < numberOfTests; i++) 
        {
            var example = faker.Commerce.ProductName();
            var minLength = example.Length + (new Random()).Next(1, 20);
            yield return new object[] { example, minLength };
        }
    }

    [Theory(DisplayName = nameof(MinLengthOk))]
    [Trait("Domain", "DomainValidation - Validation")]
    [MemberData(nameof(GetValuesGreaterThanMin), parameters: 3)]
    public void MinLengthOk(string target, int minLength)
    {
        Action action =
            () => DomainValidation.MinLength(target, minLength, "FildName");

        action.Should()
            .NotThrow<EntityValidationException>();
    }

    private static IEnumerable<object[]> GetValuesGreaterThanMin(
        int numberOfTests = 5)
    {
        var faker = new Faker();
        for (int i = 0; i < numberOfTests; i++)
        {
            var example = faker.Commerce.ProductName();
            var minLength = example.Length - (new Random()).Next(1, 5);
            yield return new object[] { example, minLength };
        }
    }

    [Theory(DisplayName = nameof(MaxLengthThrowWhenGreater))]
    [Trait("Domain", "DomainValidation - Validation")]
    [MemberData(nameof(GetValuesGreaterThanMax), parameters: 3)]
    public void MaxLengthThrowWhenGreater(string target, int maxLength)
    {
        Action action =
            () => DomainValidation.MaxLength(target, maxLength, "FildName");

        action.Should()
            .Throw<EntityValidationException>()
            .WithMessage($"FildName should be less or equal than {maxLength} characters long");
    }

    private static IEnumerable<object[]> GetValuesGreaterThanMax(
        int numberOfTests = 5)
    {
        var faker = new Faker();
        for (int i = 0; i < (numberOfTests - 1); i++)
        {
            var example = faker.Commerce.ProductName();
            var maxLength = example.Length - (new Random()).Next(1, 5);
            yield return new object[] { example, maxLength };
        }
    }


    [Theory(DisplayName = nameof(MaxLengthOk))]
    [Trait("Domain", "DomainValidation - Validation")]
    [MemberData(nameof(GetValuesLessThanMax), parameters: 3)]
    public void MaxLengthOk(string target, int maxLength)
    {
        Action action =
            () => DomainValidation.MaxLength(target, maxLength, "FildName");

        action.Should()
            .NotThrow<EntityValidationException>();
    }

    private static IEnumerable<object[]> GetValuesLessThanMax(
        int numberOfTests = 5)
    {
        var faker = new Faker();
        for (int i = 0; i < (numberOfTests - 1); i++)
        {
            var example = faker.Commerce.ProductName();
            var maxLength = example.Length + (new Random()).Next(0, 5);
            yield return new object[] { example, maxLength };
        }
    }
}
