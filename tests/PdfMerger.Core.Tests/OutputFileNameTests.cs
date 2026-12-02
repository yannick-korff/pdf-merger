namespace PdfMerger.Core.Tests;

public class OutputFileNameTests
{
    [Theory]
    [InlineData("report", "report.pdf")]
    [InlineData("report.pdf", "report.pdf")]
    [InlineData("Report.PDF", "Report.PDF")]
    [InlineData("  invoice 2026  ", "invoice 2026.pdf")]
    [InlineData("a/b\\c:d*e?f\"g<h>i|j", "abcdefghij.pdf")]
    [InlineData("report.", "report.pdf")]
    [InlineData("version 1.2", "version 1.2.pdf")]
    [InlineData("Übersicht", "Übersicht.pdf")]
    public void TheTypedNameIsCleanedAndEndsWithPdf(string typedName, string expected)
    {
        Assert.Equal(expected, OutputFileName.Normalize(typedName));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("???")]
    [InlineData(".pdf")]
    [InlineData("...")]
    public void ANameWithoutUsableCharactersGivesTheDefault(string? typedName)
    {
        Assert.Equal(OutputFileName.Default, OutputFileName.Normalize(typedName));
    }

    [Fact]
    public void ControlCharactersAreRemoved()
    {
        Assert.Equal("ab.pdf", OutputFileName.Normalize("a\tb\n"));
    }
}
