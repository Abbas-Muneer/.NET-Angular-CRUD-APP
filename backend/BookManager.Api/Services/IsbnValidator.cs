namespace BookManager.Api.Services;

public static class IsbnValidator
{
    public static bool IsValid(string isbn)
    {
        var normalized = Normalize(isbn);

        if (normalized.Length is < 10 or > 13)
        {
            return false;
        }

        return normalized.All(char.IsDigit);
    }

    public static string Normalize(string isbn)
    {
        return isbn.Replace("-", string.Empty, StringComparison.Ordinal);
    }
}
