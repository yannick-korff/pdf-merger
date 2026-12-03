namespace PdfMerger.Core;

/// <summary>The reasons why a file cannot be merged.</summary>
public enum PdfLoadError
{
    None,

    NotAPdf,

    /// <summary>The file needs a password to be opened. A file that only forbids changes is accepted.</summary>
    PasswordProtected,

    /// <summary>The file has a PDF header, but its content cannot be read.</summary>
    Damaged,

    NoPages,

    /// <summary>The file is larger than the user interface accepts. PdfLoader itself sets no limit.</summary>
    TooLarge,
}
