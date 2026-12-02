namespace PdfMerger.Web.Tests;

public class StatusMessagesTests
{
    [Theory]
    [InlineData(PdfLoadError.NotAPdf, "x.pdf is not a PDF file.")]
    [InlineData(PdfLoadError.PasswordProtected, "x.pdf is protected with a password and cannot be merged.")]
    [InlineData(PdfLoadError.Damaged, "x.pdf is damaged and cannot be read.")]
    [InlineData(PdfLoadError.NoPages, "x.pdf has no pages.")]
    [InlineData(PdfLoadError.TooLarge, "x.pdf is larger than 100 MB.")]
    public void EveryLoadErrorNamesTheFileAndTheReason(PdfLoadError error, string expected)
    {
        PdfLoadResult result = PdfLoadResult.Failure("x.pdf", error);

        Assert.Equal(expected, StatusMessages.ForLoadError(result));
    }

    [Theory]
    [InlineData(1, "1 page")]
    [InlineData(0, "0 pages")]
    [InlineData(2, "2 pages")]
    public void PagesUseTheSingularOnlyForOne(int count, string expected)
    {
        Assert.Equal(expected, StatusMessages.Pages(count));
    }

    [Fact]
    public void OnlyRejectedFilesGiveNoAddedSentence()
    {
        PdfLoadResult[] results =
        [
            PdfLoadResult.Failure("a.txt", PdfLoadError.NotAPdf),
            PdfLoadResult.Failure("b.pdf", PdfLoadError.Damaged),
        ];

        Assert.Equal("a.txt is not a PDF file. b.pdf is damaged and cannot be read.",
            StatusMessages.ForLoadedFiles(results));
    }
}
