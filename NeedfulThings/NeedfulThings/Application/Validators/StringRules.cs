using BookStore.Domain.Exceptions;

namespace BookStore.Application.Validators;

public static class StringRules
{
    public static string Required(string? value, string field)
    {
        if (value == null)
        {
            throw new ValidationException(field + " is required.");
        }

        string trimmed = value.Trim();

        if (trimmed.Length == 0)
        {
            throw new ValidationException(field + " is required.");
        }

        return trimmed;
    }

    public static string? Optional(string? value)
    {
        if (value == null)
        {
            return null;
        }

        string trimmed = value.Trim();

        if (trimmed.Length == 0)
        {
            return null;
        }

        return trimmed;
    }
}