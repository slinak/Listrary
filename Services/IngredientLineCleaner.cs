using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace ListManager.Services;

/// <summary>
/// Cleans one pasted or imported ingredient line. It takes out list decoration that recipe sites,
/// word processors and OCR leave behind, such as bullets, checkbox glyphs (▢ ☐ ✓), "[ ]" markers,
/// leading dashes and invisible characters, and keeps the ingredient text itself.
/// </summary>
public static partial class IngredientLineCleaner
{
    // Leading marker characters that aren't symbols by Unicode category (symbols are handled generically).
    private const string LeadingMarkers =
        "-*+>=" +
        "•·‣⁃∙⋅・･" + // • · ‣ ⁃ ∙ ⋅ ・ ･
        "‐‑‒–—―−" +       // hyphens, en/em dashes, minus
        "»›";                                      // » ›

    public static string Clean(string? line)
    {
        if (string.IsNullOrEmpty(line))
            return string.Empty;

        var text = NormalizeWhitespace(line);

        // Strip repeatedly, since markers stack up, e.g. "• ▢ 2 cups flour" or "- [ ] 1 egg".
        while (text.Length > 0)
        {
            var checkbox = CheckboxRegex().Match(text);
            if (checkbox.Success)
            {
                text = text[checkbox.Length..].TrimStart();
                continue;
            }

            if (!Rune.TryGetRuneAt(text, 0, out var rune) || !IsMarker(rune))
                break;
            text = text[rune.Utf16SequenceLength..].TrimStart();
        }

        return text.TrimEnd();
    }

    private static bool IsMarker(Rune rune)
    {
        if (rune.IsBmp && LeadingMarkers.Contains((char)rune.Value))
            return true;

        // "Other symbol" covers bullets and checkboxes (▢ □ ☐ ☑ ✓ ✔ ✗ ■ ● ○ ◦ ► ➤ ★ ♦) and emoji (✅ ⬜ 🔲 🥕).
        // Fractions (½) are numbers and the degree sign is skipped, so quantities and temperatures survive.
        return Rune.GetUnicodeCategory(rune) == UnicodeCategory.OtherSymbol && rune.Value != '°';
    }

    private static string NormalizeWhitespace(string line)
    {
        var builder = new StringBuilder(line.Length);
        foreach (var c in line)
        {
            switch (c)
            {
                // Zero-width spaces/joiners, word joiner, BOM, soft hyphen and emoji variation selectors.
                case '​' or '‌' or '‍' or '⁠' or '﻿' or '­' or '︎' or '️':
                    continue;
                default:
                    builder.Append(char.IsWhiteSpace(c) ? ' ' : c); // tabs, non-breaking and thin spaces
                    break;
            }
        }
        return CollapseSpacesRegex().Replace(builder.ToString(), " ").Trim();
    }

    // "[ ]", "[x]", "[X]", "[✓]", "[*]" and "( )" checkbox markers at the start of a line.
    [GeneratedRegex(@"^(\[\s*[xX✓✔*]?\s*\]|\(\s*\))")]
    private static partial Regex CheckboxRegex();

    [GeneratedRegex(@" {2,}")]
    private static partial Regex CollapseSpacesRegex();
}
