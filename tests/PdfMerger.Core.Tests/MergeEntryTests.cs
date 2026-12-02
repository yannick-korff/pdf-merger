namespace PdfMerger.Core.Tests;

public class MergeEntryTests
{
    private static MergeEntry CreateEntry(int pageCount)
    {
        SourcePdf pdf = PdfLoader.Load("a.pdf", TestPdfs.Create(fileNumber: 1, pageCount)).Pdf!;
        return new MergeList().Add(pdf);
    }

    [Fact]
    public void AllPagesAreSelectedAtFirst()
    {
        MergeEntry entry = CreateEntry(pageCount: 4);

        Assert.Equal([1, 2, 3, 4], entry.SelectedPageNumbers);
        Assert.Equal(4, entry.SelectedPageCount);
        Assert.False(entry.HasRemovedPages);
    }

    [Fact]
    public void ARemovedPageIsLeftOutAndTheOrderStays()
    {
        MergeEntry entry = CreateEntry(pageCount: 4);

        entry.TogglePage(3);
        entry.TogglePage(1);

        Assert.Equal([2, 4], entry.SelectedPageNumbers);
        Assert.False(entry.IsPageSelected(1));
        Assert.True(entry.IsPageSelected(2));
        Assert.True(entry.HasRemovedPages);
    }

    [Fact]
    public void ToggleTwiceBringsThePageBack()
    {
        MergeEntry entry = CreateEntry(pageCount: 3);

        entry.TogglePage(2);
        entry.TogglePage(2);

        Assert.Equal([1, 2, 3], entry.SelectedPageNumbers);
    }

    [Fact]
    public void SelectAllPagesBringsBackEveryRemovedPage()
    {
        MergeEntry entry = CreateEntry(pageCount: 3);
        entry.TogglePage(1);
        entry.TogglePage(3);

        entry.SelectAllPages();

        Assert.Equal(3, entry.SelectedPageCount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    public void APageNumberOutsideTheFileIsRejected(int pageNumber)
    {
        MergeEntry entry = CreateEntry(pageCount: 3);

        Assert.Throws<ArgumentOutOfRangeException>(() => entry.TogglePage(pageNumber));
    }
}
