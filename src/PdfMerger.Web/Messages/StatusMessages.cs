namespace PdfMerger.Web.Messages;

/// <summary>
/// The texts of the status line below the drop zone. They are read out by screen readers,
/// so every text names the file and says what happened, without relying on what is shown on the screen.
/// </summary>
public static class StatusMessages
{
    public static string ForLoadedFiles(IReadOnlyList<PdfLoadResult> results)
    {
        var sentences = new List<string>();
        List<PdfLoadResult> added = results.Where(result => result.Succeeded).ToList();

        if (added.Count > 0)
        {
            int pageCount = added.Sum(result => result.Pdf!.PageCount);
            sentences.Add($"Added {Files(added.Count)} with {Pages(pageCount)}.");
        }

        foreach (PdfLoadResult result in results.Where(result => !result.Succeeded))
        {
            sentences.Add(ForLoadError(result));
        }

        return string.Join(" ", sentences);
    }

    public static string ForLoadError(PdfLoadResult result)
    {
        string name = result.FileName;

        return result.Error switch
        {
            PdfLoadError.NotAPdf => $"{name} is not a PDF file.",
            PdfLoadError.PasswordProtected => $"{name} is protected with a password and cannot be merged.",
            PdfLoadError.Damaged => $"{name} is damaged and cannot be read.",
            PdfLoadError.NoPages => $"{name} has no pages.",
            PdfLoadError.TooLarge => $"{name} is larger than {FileSizeLimits.MaximumMegabytes} MB.",
            _ => $"{name} cannot be used.",
        };
    }

    public static string ForMerge(int pageCount, int fileCount, string fileName)
    {
        return $"Merged {Pages(pageCount)} from {Files(fileCount)} into {fileName}.";
    }

    public static string ForMergeFailure()
    {
        return "The files could not be merged. One of them may use a feature that the merger does not support.";
    }

    public static string ForMove(string fileName, int position, int count)
    {
        return $"{fileName} moved to position {position} of {count}.";
    }

    public static string ForRemove(string fileName)
    {
        return $"Removed {fileName}.";
    }

    public static string ForClear()
    {
        return "Removed all files.";
    }

    public static string ForPageToggle(MergeEntry entry, int pageNumber)
    {
        string action = entry.IsPageSelected(pageNumber) ? "is kept" : "is left out";
        return $"Page {pageNumber} of {entry.FileName} {action}. Kept: {entry.SelectedPageCount} of {Pages(entry.PageCount)}.";
    }

    public static string ForSelectAllPages(MergeEntry entry)
    {
        return $"All {Pages(entry.PageCount)} of {entry.FileName} are kept.";
    }

    public static string Files(int count)
    {
        return count == 1 ? "1 file" : $"{count} files";
    }

    public static string Pages(int count)
    {
        return count == 1 ? "1 page" : $"{count} pages";
    }
}
