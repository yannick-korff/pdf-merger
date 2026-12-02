using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfMerger.Core.Tests;

/// <summary>
/// Makes small PDF files for the tests, so no binary test files are needed in the repository.
///
/// Every page gets its own width, from which its origin can be read after the merge:
/// the width is the number of the file times 100 plus the page number. Page 3 of file 2 is
/// therefore 203 points wide. The pages are empty, because text would need a font, and fonts
/// are not needed to merge pages.
/// </summary>
public static class TestPdfs
{
    public static byte[] Create(int fileNumber, int pageCount)
    {
        using var document = new PdfDocument();

        for (int pageNumber = 1; pageNumber <= pageCount; pageNumber++)
        {
            AddPage(document, PageWidth(fileNumber, pageNumber));
        }

        return Save(document);
    }

    public static byte[] CreateWithUserPassword(string password)
    {
        using var document = new PdfDocument();
        AddPage(document, PageWidth(1, 1));
        document.SecuritySettings.UserPassword = password;
        document.SecuritySettings.OwnerPassword = password + "-owner";
        return Save(document);
    }

    /// <summary>
    /// A file that everybody can open, but whose owner forbids changes. Many forms and
    /// statements from banks are like this, and the merger should still accept them.
    /// </summary>
    public static byte[] CreateWithOwnerPasswordOnly()
    {
        using var document = new PdfDocument();
        AddPage(document, PageWidth(1, 1));
        document.SecuritySettings.OwnerPassword = "owner";
        document.SecuritySettings.PermitModifyDocument = false;
        return Save(document);
    }

    /// <summary>
    /// A valid PDF with an empty page tree. PDFsharp refuses to save such a file,
    /// so it is written by hand: two objects, the table with their positions and the trailer.
    /// </summary>
    public static byte[] CreateWithoutPages()
    {
        var text = new System.Text.StringBuilder();
        text.Append("%PDF-1.4\n");

        int catalogPosition = text.Length;
        text.Append("1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

        int pagesPosition = text.Length;
        text.Append("2 0 obj\n<< /Type /Pages /Kids [] /Count 0 >>\nendobj\n");

        // Every line of the table has exactly 20 bytes, so it ends with a space and a line feed.
        int tablePosition = text.Length;
        text.Append("xref\n0 3\n");
        text.Append("0000000000 65535 f \n");
        text.Append($"{catalogPosition:D10} 00000 n \n");
        text.Append($"{pagesPosition:D10} 00000 n \n");
        text.Append("trailer\n<< /Size 3 /Root 1 0 R >>\n");
        text.Append($"startxref\n{tablePosition}\n%%EOF\n");

        return System.Text.Encoding.ASCII.GetBytes(text.ToString());
    }

    public static int PageWidth(int fileNumber, int pageNumber)
    {
        return fileNumber * 100 + pageNumber;
    }

    /// <summary>The widths of all pages of a PDF, in the order of the pages.</summary>
    public static List<int> ReadPageWidths(byte[] content)
    {
        using var stream = new MemoryStream(content);
        using PdfDocument document = PdfReader.Open(stream, PdfDocumentOpenMode.Import);

        var widths = new List<int>();

        foreach (PdfPage page in document.Pages)
        {
            widths.Add((int)Math.Round(page.Width.Point));
        }

        return widths;
    }

    private static void AddPage(PdfDocument document, int widthInPoints)
    {
        PdfPage page = document.AddPage();
        page.Width = PdfSharp.Drawing.XUnit.FromPoint(widthInPoints);
        page.Height = PdfSharp.Drawing.XUnit.FromPoint(400);
    }

    private static byte[] Save(PdfDocument document)
    {
        using var output = new MemoryStream();
        document.Save(output);
        return output.ToArray();
    }
}
