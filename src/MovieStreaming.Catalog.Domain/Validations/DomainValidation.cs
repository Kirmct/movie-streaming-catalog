using MovieStreaming.Catalog.Domain.Exceptions;

namespace MovieStreaming.Catalog.Domain.Validations;
public class DomainValidation
{
    public static void NotNull(object? target, string fildName)
    {
        if (target is null) 
            throw new EntityValidationException($"{fildName} should not be null");
    }

    public static void NotNullOrEmpty(string? target, string fildName)
    {
        if (string.IsNullOrWhiteSpace(target))
            throw new EntityValidationException($"{fildName} should not be null or empty");
    }

    public static void MinLength(string target, int minLength, string fildName)
    {
        if (target.Length < minLength)
            throw new EntityValidationException($"{fildName} should be at least {minLength} characters long");
    }

    public static void MaxLength(string target, int maxLength, string fildName)
    {
        if (target.Length > maxLength)
            throw new EntityValidationException($"{fildName} should be less or equal than {maxLength} characters long");        
    }
}
