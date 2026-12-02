namespace PdfMerger.Core;

/// <summary>The reasons why a file cannot be merged.</summary>
public enum PdfLoadError
{
    None,

    /// <summary>The file does not start with a PDF header, for example a Word document or an image.</summary>
    NotAPdf,

    /// <summary>The file can only be opened with a password.</summary>
    PasswordProtected,

    /// <summary>The file has a PDF header, but its content cannot be read.</summary>
    Damaged,

    /// <summary>The file is a valid PDF without any page.</summary>
    NoPages,

    /// <summary>The file is larger than the user interface accepts. PdfLoader itself sets no limit.</summary>
    TooLarge,
}
