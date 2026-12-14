using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Hafaka.Customers
{
    public static class CustomerTextRules
    {
        public const string AllowedSymbols = "-/._";
        public const string AllowedDescription = "letters, numbers and - / . _ (no spaces)";
        public const string CodeWordTag = "{codeword}";
        public const string ItemsTag = "{items}";
        public const string NoCodeWord = "(no code word)";

        private static readonly Regex TagPattern = new(@"\{[^{}]*\}");

        public static bool IsAllowed(char c) => char.IsLetterOrDigit(c) || AllowedSymbols.IndexOf(c) >= 0;

        public static bool IsClean(string text)
        {
            if (string.IsNullOrEmpty(text))
                return true;
            return text.All(IsAllowed);
        }

        // NOTE: Drops every character that isn't allowed. Returns the same string (no allocation) when it's already clean.
        public static string Sanitize(string text)
        {
            if (IsClean(text))
                return text ?? string.Empty;
            var builder = new StringBuilder(text.Length);
            foreach (var c in text.Where(IsAllowed))
                builder.Append(c);
            return builder.ToString();
        }

        // NOTE: The first tag that isn't {codeword} or {items}, or null.
        public static string FindUnknownTag(string text)
        {
            if (string.IsNullOrEmpty(text))
                return null;
            foreach (Match match in TagPattern.Matches(text))
                if (match.Value != CodeWordTag && match.Value != ItemsTag)
                    return match.Value;
            return null;
        }

        // NOTE: Used by the game AND the editor preview, so both always read the same.
        public static string FillTags(string template, string codeWord, string itemsText) =>
            (template ?? string.Empty)
                .Replace(CodeWordTag, string.IsNullOrEmpty(codeWord) ? NoCodeWord : codeWord)
                .Replace(ItemsTag, itemsText ?? string.Empty);
    }
}