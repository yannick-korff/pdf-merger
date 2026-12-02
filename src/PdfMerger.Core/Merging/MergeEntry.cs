namespace PdfMerger.Core;

/// <summary>
/// One file in the list of files to merge, together with the pages that are left out.
/// Pages are numbered from 1, as in every PDF viewer.
/// </summary>
public sealed class MergeEntry
{
    private readonly SortedSet<int> removedPages = new();

    internal MergeEntry(int id, SourcePdf pdf)
    {
        Id = id;
        Pdf = pdf;
    }

    /// <summary>
    /// Tells apart two entries of the same file, because the same file can be added twice.
    /// The user interface uses it to keep each entry with its own elements when the order changes.
    /// </summary>
    public int Id { get; }

    public SourcePdf Pdf { get; }

    public string FileName => Pdf.FileName;

    public int PageCount => Pdf.PageCount;

    public int SelectedPageCount => PageCount - removedPages.Count;

    public bool HasRemovedPages => removedPages.Count > 0;

    /// <summary>The page numbers that go into the merged file, in their original order.</summary>
    public IReadOnlyList<int> SelectedPageNumbers
    {
        get
        {
            var pageNumbers = new List<int>();

            for (int pageNumber = 1; pageNumber <= PageCount; pageNumber++)
            {
                if (IsPageSelected(pageNumber))
                {
                    pageNumbers.Add(pageNumber);
                }
            }

            return pageNumbers;
        }
    }

    public bool IsPageSelected(int pageNumber)
    {
        CheckPageNumber(pageNumber);
        return !removedPages.Contains(pageNumber);
    }

    /// <summary>Removes a selected page or brings back a removed one.</summary>
    public void TogglePage(int pageNumber)
    {
        CheckPageNumber(pageNumber);

        if (removedPages.Contains(pageNumber))
        {
            removedPages.Remove(pageNumber);
        }
        else
        {
            removedPages.Add(pageNumber);
        }
    }

    public void SelectAllPages()
    {
        removedPages.Clear();
    }

    private void CheckPageNumber(int pageNumber)
    {
        if (pageNumber < 1 || pageNumber > PageCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(pageNumber), pageNumber, $"The file has the pages 1 to {PageCount}.");
        }
    }
}
