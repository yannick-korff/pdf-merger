namespace PdfMerger.Core.Tests;

public class MergeListTests
{
    /// <summary>A list with the files "a.pdf", "b.pdf", "c.pdf" and so on, each with two pages.</summary>
    private static MergeList CreateList(int fileCount)
    {
        var list = new MergeList();

        for (int fileNumber = 1; fileNumber <= fileCount; fileNumber++)
        {
            string fileName = $"{(char)('a' + fileNumber - 1)}.pdf";
            list.Add(LoadPdf(fileName, fileNumber, pageCount: 2));
        }

        return list;
    }

    private static SourcePdf LoadPdf(string fileName, int fileNumber, int pageCount)
    {
        return PdfLoader.Load(fileName, TestPdfs.Create(fileNumber, pageCount)).Pdf!;
    }

    private static string FileNames(MergeList list)
    {
        return string.Join(" ", list.Entries.Select(entry => entry.FileName));
    }

    [Fact]
    public void FilesAreKeptInTheOrderTheyWereAdded()
    {
        MergeList list = CreateList(3);

        Assert.Equal("a.pdf b.pdf c.pdf", FileNames(list));
        Assert.Equal(3, list.Count);
    }

    [Fact]
    public void TheSameFileCanBeAddedTwiceAndGetsTwoEntries()
    {
        var list = new MergeList();
        SourcePdf pdf = LoadPdf("a.pdf", fileNumber: 1, pageCount: 2);

        MergeEntry first = list.Add(pdf);
        MergeEntry second = list.Add(pdf);

        Assert.Equal(2, list.Count);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void MoveUpSwapsWithThePreviousEntry()
    {
        MergeList list = CreateList(3);

        list.MoveUp(list.Entries[2]);

        Assert.Equal("a.pdf c.pdf b.pdf", FileNames(list));
    }

    [Fact]
    public void MoveDownSwapsWithTheNextEntry()
    {
        MergeList list = CreateList(3);

        list.MoveDown(list.Entries[0]);

        Assert.Equal("b.pdf a.pdf c.pdf", FileNames(list));
    }

    [Fact]
    public void TheFirstEntryCannotMoveUpAndTheLastCannotMoveDown()
    {
        MergeList list = CreateList(3);

        list.MoveUp(list.Entries[0]);
        list.MoveDown(list.Entries[2]);

        Assert.Equal("a.pdf b.pdf c.pdf", FileNames(list));
        Assert.True(list.IsFirst(list.Entries[0]));
        Assert.True(list.IsLast(list.Entries[2]));
    }

    [Theory]
    [InlineData(0, 2, "b.pdf c.pdf a.pdf d.pdf")]
    [InlineData(3, 1, "a.pdf d.pdf b.pdf c.pdf")]
    [InlineData(1, 1, "a.pdf b.pdf c.pdf d.pdf")]
    [InlineData(0, 3, "b.pdf c.pdf d.pdf a.pdf")]
    public void AMovedEntryTakesThePlaceOfTheEntryItWasDroppedOn(int fromIndex, int toIndex, string expectedOrder)
    {
        MergeList list = CreateList(4);

        list.Move(fromIndex, toIndex);

        Assert.Equal(expectedOrder, FileNames(list));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, 3)]
    [InlineData(3, 0)]
    public void APositionOutsideTheListIsRejected(int fromIndex, int toIndex)
    {
        MergeList list = CreateList(3);

        Assert.Throws<ArgumentOutOfRangeException>(() => list.Move(fromIndex, toIndex));
    }

    [Fact]
    public void RemoveTakesOnlyThatEntryOut()
    {
        MergeList list = CreateList(3);

        list.Remove(list.Entries[1]);

        Assert.Equal("a.pdf c.pdf", FileNames(list));
    }

    [Fact]
    public void ClearEmptiesTheList()
    {
        MergeList list = CreateList(3);

        list.Clear();

        Assert.Equal(0, list.Count);
        Assert.False(list.CanMerge);
    }

    [Fact]
    public void PageCountsAddUpOverAllFiles()
    {
        MergeList list = CreateList(3);

        list.Entries[1].TogglePage(2);

        Assert.Equal(6, list.TotalPageCount);
        Assert.Equal(5, list.SelectedPageCount);
    }

    [Fact]
    public void AnEmptyListCannotBeMerged()
    {
        Assert.False(new MergeList().CanMerge);
    }

    [Fact]
    public void AListWithAllPagesRemovedCannotBeMerged()
    {
        MergeList list = CreateList(1);

        list.Entries[0].TogglePage(1);
        list.Entries[0].TogglePage(2);

        Assert.False(list.CanMerge);
    }
}
