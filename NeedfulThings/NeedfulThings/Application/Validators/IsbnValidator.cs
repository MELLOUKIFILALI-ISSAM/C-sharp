namespace BookStore.Application.Validators;

public static class IsbnValidator
{
    public static bool IsValid(string? isbn)
    {
        if (isbn == null)
        {
            return false;
        }

        if (isbn.Length != 13)
        {
            return false;
        }

        int sum = 0;

        for (int i = 0; i < 13; i++)
        {
            char c = isbn[i];

            if (c < '0' || c > '9')
            {
                return false;
            }

            int digit = c - '0';

            if (i % 2 == 0)
            {
                sum += digit;
            }
            else
            {
                sum += digit * 3;
            }
        }

        return sum % 10 == 0;
    }
}