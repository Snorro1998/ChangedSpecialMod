using System;
using System.Linq;
using System.Text.RegularExpressions;

namespace ChangedSpecialMod.Common
{
    public static class StringUtils
    {
        public static string GetAlphaNumeric(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return Regex.Replace(text, @"[^a-zA-Z0-9]", "");
        }

        public static string RemoveColorTag(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            return Regex.Replace(text, @"\[c/[0-9A-Fa-f]{6}:(.*?)\]", "$1");
        }

        // Converts a string like 'lava shark' to 'LavaShark'
        public static string ToPascalCase(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            return string.Concat(
                input.Split(new[] { ' ', '_', '-', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                     .Select(word => char.ToUpperInvariant(word[0]) + word.Substring(1).ToLowerInvariant())
            );
        }
    }
}
