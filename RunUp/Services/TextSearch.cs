using System.Globalization;

namespace RunUp.Services
{
    public static class TextSearch
    {
        private static readonly CompareInfo Polish = CultureInfo.GetCultureInfo("pl-PL").CompareInfo;

        public static bool ContainsText(this string? text, string? query) =>
            string.IsNullOrWhiteSpace(query)
            || (text != null && Polish.IndexOf(text, query.Trim(), CompareOptions.IgnoreCase) >= 0);
    }
}
