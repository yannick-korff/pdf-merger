namespace PdfMerger.Core;

/// <summary>
/// A PDF file that was read successfully, with its content and its number of pages.
/// Only <see cref="PdfLoader"/> creates it, so every instance is known to be a readable PDF.
/// </summary>
public sealed class SourcePdf
{
    internal SourcePdf(string fileName, byte[] content, int pageCount)
    {
        FileName = fileName;
        Content = content;
        PageCount = pageCount;
    }

    public string FileName { get; }

    public byte[] Content { get; }

    public int PageCount { get; }
}
