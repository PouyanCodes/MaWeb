
using System.Text.RegularExpressions;

namespace MaWeb.Application.Tools.Validators
{
    public static partial class TextValidator
    {
        // -------------- Regex --------------

        private const int TimeoutMs = 500;


        [GeneratedRegex(@"^\d+$", RegexOptions.None, TimeoutMs)]
        private static partial Regex DigitsRegex();


        [GeneratedRegex(@"^[a-z0-9]+(-[a-z0-9]+)*$", RegexOptions.ExplicitCapture, TimeoutMs)]
        private static partial Regex SlugRegex();


        [GeneratedRegex(@"^09\d{9}$", RegexOptions.None, TimeoutMs)]
        private static partial Regex IranMobileRegex();


        [GeneratedRegex(@"^[\w\s\u0600-\u06FF\.\-\\(\\)]+$", RegexOptions.None, TimeoutMs)]
        private static partial Regex SafeTextRegex();


        // -------------- Functions --------------


        public static bool IsNumeric(string? text)
        => !string.IsNullOrWhiteSpace(text) && DigitsRegex().IsMatch(text);

        public static bool IsValidSlug(string? text)
            => !string.IsNullOrWhiteSpace(text) && SlugRegex().IsMatch(text);

        public static bool IsValidIranMobile(string? text)
            => !string.IsNullOrWhiteSpace(text) && IranMobileRegex().IsMatch(text);

        public static bool IsSafeText(string? text)
        => !string.IsNullOrWhiteSpace(text) && SafeTextRegex().IsMatch(text);

    }
}
