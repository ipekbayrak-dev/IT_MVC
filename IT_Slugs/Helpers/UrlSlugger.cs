using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace IT_Slugs.Helpers
{
    public static class UrlSlugger
    {
        public static string GenerateSlug(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;
            // Convert to lower case
            string slug = input.ToLowerInvariant();
            slug = RemoveDiacritics(slug);
            // Remove invalid characters
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");
            // Replace multiple spaces with a single space
            slug = Regex.Replace(slug, @"\s+", " ").Trim();
            // Replace spaces with hyphens
            slug = slug.Replace(" ", "-");
            return slug;
        }

        private static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();
            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }
    }
}
