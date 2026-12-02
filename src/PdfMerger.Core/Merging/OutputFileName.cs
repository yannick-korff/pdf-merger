namespace PdfMerger.Core;

/// <summary>
/// Makes a valid name for the merged file from what the user typed.
/// The browser saves the file under this name, so it must work on Windows, macOS and Linux.
/// </summary>
public static class OutputFileName
{
    public const string Default = "merged.pdf";

    private const string Extension = ".pdf";

    /// <summary>Characters that Windows does not allow in file names. macOS and Linux forbid even fewer.</summary>
    private static readonly char[] ForbiddenCharacters = ['\\', '/', ':', '*', '?', '"', '<', '>', '|'];

    public static string Normalize(string? typedName)
    {
        string name = RemoveForbiddenCharacters(typedName ?? "");

        // Windows also drops dots and spaces at the end of a name, so "report." would become "report".
        name = name.Trim().TrimEnd('.', ' ');

        if (name.Length == 0 || name.Equals(Extension, StringComparison.OrdinalIgnoreCase))
        {
            return Default;
        }

        if (!name.EndsWith(Extension, StringComparison.OrdinalIgnoreCase))
        {
            name += Extension;
        }

        return name;
    }

    private static string RemoveForbiddenCharacters(string name)
    {
        var result = new System.Text.StringBuilder(name.Length);

        foreach (char character in name)
        {
            bool isAllowed = !char.IsControl(character) && !ForbiddenCharacters.Contains(character);

            if (isAllowed)
            {
                result.Append(character);
            }
        }

        return result.ToString();
    }
}
