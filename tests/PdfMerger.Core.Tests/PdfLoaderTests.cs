using System.Text;

namespace PdfMerger.Core.Tests;

public class PdfLoaderTests
{
    [Fact]
    public void AValidFileIsLoadedWithItsPageCount()
    {
        byte[] content = TestPdfs.Create(fileNumber: 1, pageCount: 3);

        PdfLoadResult result = PdfLoader.Load("report.pdf", content);

        Assert.True(result.Succeeded);
        Assert.Equal(PdfLoadError.None, result.Error);
        Assert.Equal("report.pdf", result.Pdf!.FileName);
        Assert.Equal(3, result.Pdf.PageCount);
        Assert.Same(content, result.Pdf.Content);
    }

    [Fact]
    public void AFileWithoutPdfHeaderIsNotAPdf()
    {
        byte[] content = Encoding.ASCII.GetBytes("This is a text file.");

        PdfLoadResult result = PdfLoader.Load("notes.txt", content);

        Assert.False(result.Succeeded);
        Assert.Null(result.Pdf);
        Assert.Equal(PdfLoadError.NotAPdf, result.Error);
        Assert.Equal("notes.txt", result.FileName);
    }

    [Fact]
    public void AnEmptyFileIsNotAPdf()
    {
        PdfLoadResult result = PdfLoader.Load("empty.pdf", []);

        Assert.Equal(PdfLoadError.NotAPdf, result.Error);
    }

    [Fact]
    public void BytesInFrontOfTheHeaderAreAccepted()
    {
        byte[] garbage = Encoding.ASCII.GetBytes("garbage from a mail program\r\n");
        byte[] content = [.. garbage, .. TestPdfs.Create(fileNumber: 1, pageCount: 2)];

        PdfLoadResult result = PdfLoader.Load("mail.pdf", content);

        Assert.True(result.Succeeded);
        Assert.Equal(2, result.Pdf!.PageCount);
    }

    [Fact]
    public void AFileThatEndsAfterTheHeaderIsDamaged()
    {
        byte[] complete = TestPdfs.Create(fileNumber: 1, pageCount: 2);
        byte[] truncated = complete[..20];

        PdfLoadResult result = PdfLoader.Load("broken.pdf", truncated);

        Assert.Equal(PdfLoadError.Damaged, result.Error);
    }

    [Fact]
    public void AFileWithAUserPasswordIsPasswordProtected()
    {
        byte[] content = TestPdfs.CreateWithUserPassword("secret");

        PdfLoadResult result = PdfLoader.Load("secret.pdf", content);

        Assert.Equal(PdfLoadError.PasswordProtected, result.Error);
    }

    [Fact]
    public void AFileWithOnlyAnOwnerPasswordCanBeLoaded()
    {
        byte[] content = TestPdfs.CreateWithOwnerPasswordOnly();

        PdfLoadResult result = PdfLoader.Load("form.pdf", content);

        Assert.True(result.Succeeded);
        Assert.Equal(1, result.Pdf!.PageCount);
    }

    [Fact]
    public void AFileWithoutPagesIsReported()
    {
        byte[] content = TestPdfs.CreateWithoutPages();

        PdfLoadResult result = PdfLoader.Load("blank.pdf", content);

        Assert.Equal(PdfLoadError.NoPages, result.Error);
    }
}
