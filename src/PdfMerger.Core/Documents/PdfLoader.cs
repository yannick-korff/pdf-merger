using System.Text;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;

namespace PdfMerger.Core;

/// <summary>
/// Reads a file once when it is added, so a damaged or protected file is reported right away
/// and not only when the files are merged.
/// </summary>
public static class PdfLoader
{
    /// <summary>
    /// A PDF file should start with its header, but some programs put a few bytes in front of it,
    /// for example a mail program. Adobe Reader looks for the header within the first 1024 bytes
    /// and ignores what comes before, so this is done here too.
    /// </summary>
    private const int HeaderSearchLength = 1024;

    private static readonly byte[] PdfHeader = Encoding.ASCII.GetBytes("%PDF-");

    public static PdfLoadResult Load(string fileName, byte[] content)
    {
        int headerPosition = FindHeader(content);

        if (headerPosition < 0)
        {
            return PdfLoadResult.Failure(fileName, PdfLoadError.NotAPdf);
        }

        // PDFsharp needs the header at the start, because the positions inside the file count from there.
        if (headerPosition > 0)
        {
            content = content[headerPosition..];
        }

        return ReadPageCount(fileName, content);
    }

    /// <summary>The position of the header, or -1 if the file has none.</summary>
    private static int FindHeader(byte[] content)
    {
        int searchLength = Math.Min(content.Length, HeaderSearchLength);
        ReadOnlySpan<byte> start = content.AsSpan(0, searchLength);

        return start.IndexOf(PdfHeader);
    }

    private static PdfLoadResult ReadPageCount(string fileName, byte[] content)
    {
        // PDFsharp asks for a password through this callback. The app never asks the user,
        // so the callback only notes that a password was needed and stops the reading.
        bool passwordWasNeeded = false;

        void RefusePassword(PdfPasswordProviderArgs arguments)
        {
            passwordWasNeeded = true;
            arguments.Abort = true;
        }

        try
        {
            using var stream = new MemoryStream(content, writable: false);
            using PdfDocument document = PdfReader.Open(stream, PdfDocumentOpenMode.Import, RefusePassword);

            if (document.PageCount == 0)
            {
                return PdfLoadResult.Failure(fileName, PdfLoadError.NoPages);
            }

            return PdfLoadResult.Success(new SourcePdf(fileName, content, document.PageCount));
        }
        catch (Exception) when (passwordWasNeeded)
        {
            return PdfLoadResult.Failure(fileName, PdfLoadError.PasswordProtected);
        }
        catch (Exception)
        {
            // A damaged file can make PDFsharp throw many different exceptions, depending on where
            // the reading fails. For the user, all of them mean the same: the file cannot be read.
            return PdfLoadResult.Failure(fileName, PdfLoadError.Damaged);
        }
    }
}
