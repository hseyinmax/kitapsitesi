using System.ComponentModel.DataAnnotations;

namespace CORE.Utils
{
    public class IsbnAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value is not string text || text.Length == 0) return true;

            var isbn = Normalize(text);
            if (isbn.Length == 13 && isbn.All(char.IsAsciiDigit) && (isbn.StartsWith("978") || isbn.StartsWith("979")))
                return isbn.Select((c, i) => (c - '0') * (i % 2 == 0 ? 1 : 3)).Sum() % 10 == 0;

            if (isbn.Length == 10 && isbn[..9].All(char.IsAsciiDigit) && (char.IsAsciiDigit(isbn[9]) || isbn[9] == 'X'))
                return isbn.Select((c, i) => (c == 'X' ? 10 : c - '0') * (10 - i)).Sum() % 11 == 0;

            return false;
        }

        public static string Normalize(string isbn) => isbn.Replace("-", "").Replace(" ", "").ToUpperInvariant();
    }
}
