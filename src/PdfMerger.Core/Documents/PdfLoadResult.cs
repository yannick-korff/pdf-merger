namespace PdfMerger.Core;

/// <summary>
/// The result of reading one file: either the readable PDF or the reason why it cannot be used.
/// A failed file is not an exception, because a wrong file is a normal case for the user.
/// </summary>
public sealed class PdfLoadResult
{
    private PdfLoadResult(string fileName, SourcePdf? pdf, PdfLoadError error)
    {
        FileName = fileName;
        Pdf = pdf;
        Error = error;
    }

    public string FileName { get; }

    /// <summary>The PDF, or null if the file cannot be used.</summary>
    public SourcePdf? Pdf { get; }

    public PdfLoadError Error { get; }

    public bool Succeeded => Pdf is not null;

    internal static PdfLoadResult Success(SourcePdf pdf)
    {
        return new PdfLoadResult(pdf.FileName, pdf, PdfLoadError.None);
    }

    /// <summary>
    /// Public, because the user interface rejects some files before they are read,
    /// for example a file that is too large for the memory of the browser.
    /// </summary>
    public static PdfLoadResult Failure(string fileName, PdfLoadError error)
    {
        return new PdfLoadResult(fileName, null, error);
    }
}
