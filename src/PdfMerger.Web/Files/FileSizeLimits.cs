namespace PdfMerger.Web.Files;

/// <summary>
/// The largest file the app accepts. Every file is held in the memory of the browser tab,
/// together with the merged file, and a WebAssembly app has far less memory than a desktop program.
/// 100 MB is far above usual documents and still leaves room for several of them.
/// </summary>
public static class FileSizeLimits
{
    public const int MaximumMegabytes = 100;

    public const long MaximumBytes = MaximumMegabytes * 1024L * 1024L;
}
