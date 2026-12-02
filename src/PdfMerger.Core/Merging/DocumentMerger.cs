using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfMerger.Core;

/// <summary>
/// Copies the selected pages of all files, in the order of the list, into one new PDF.
/// The pages keep their size, rotation, text, images and links within the page.
/// </summary>
public static class DocumentMerger
{
    public static byte[] Merge(MergeList list)
    {
        if (!list.CanMerge)
        {
            throw new InvalidOperationException("The list has no selected page to merge.");
        }

        using var mergedDocument = new PdfDocument();

        foreach (MergeEntry entry in list.Entries)
        {
            CopySelectedPages(entry, mergedDocument);
        }

        return Save(mergedDocument);
    }

    private static void CopySelectedPages(MergeEntry entry, PdfDocument mergedDocument)
    {
        // A file whose pages are all removed is not opened at all.
        if (entry.SelectedPageCount == 0)
        {
            return;
        }

        using var stream = new MemoryStream(entry.Pdf.Content, writable: false);
        using PdfDocument source = PdfReader.Open(stream, PdfDocumentOpenMode.Import);

        foreach (int pageNumber in entry.SelectedPageNumbers)
        {
            // AddPage copies the page with everything it refers to, like fonts and images.
            // So the source can be closed afterwards.
            mergedDocument.AddPage(source.Pages[pageNumber - 1]);
        }
    }

    private static byte[] Save(PdfDocument document)
    {
        using var output = new MemoryStream();
        document.Save(output);
        return output.ToArray();
    }
}
