namespace PdfMerger.Core;

/// <summary>Only <see cref="PdfLoader"/> creates it, so every instance is a readable PDF.</summary>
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
