namespace PdfMerger.Core.Tests;

/// <summary>
/// The tests read the widths of the merged pages. Each width tells from which file and which page
/// a page comes (see <see cref="TestPdfs"/>), so the order of the pages can be checked exactly.
/// </summary>
public class DocumentMergerTests
{
    private static MergeList CreateList(params int[] pageCounts)
    {
        var list = new MergeList();

        for (int index = 0; index < pageCounts.Length; index++)
        {
            int fileNumber = index + 1;
            byte[] content = TestPdfs.Create(fileNumber, pageCounts[index]);
            list.Add(PdfLoader.Load($"{fileNumber}.pdf", content).Pdf!);
        }

        return list;
    }

    [Fact]
    public void AllPagesOfAllFilesAreMergedInTheOrderOfTheList()
    {
        MergeList list = CreateList(2, 3);

        byte[] merged = DocumentMerger.Merge(list);

        Assert.Equal([101, 102, 201, 202, 203], TestPdfs.ReadPageWidths(merged));
    }

    [Fact]
    public void TheMergedFileFollowsAChangedOrder()
    {
        MergeList list = CreateList(1, 1, 2);

        list.Move(2, 0);
        list.MoveDown(list.Entries[1]);

        byte[] merged = DocumentMerger.Merge(list);

        Assert.Equal([301, 302, 201, 101], TestPdfs.ReadPageWidths(merged));
    }

    [Fact]
    public void RemovedPagesAreLeftOut()
    {
        MergeList list = CreateList(3, 3);
        list.Entries[0].TogglePage(2);
        list.Entries[1].TogglePage(1);
        list.Entries[1].TogglePage(3);

        byte[] merged = DocumentMerger.Merge(list);

        Assert.Equal([101, 103, 202], TestPdfs.ReadPageWidths(merged));
    }

    [Fact]
    public void AFileWithAllPagesRemovedAddsNothing()
    {
        MergeList list = CreateList(1, 2);
        list.Entries[0].TogglePage(1);

        byte[] merged = DocumentMerger.Merge(list);

        Assert.Equal([201, 202], TestPdfs.ReadPageWidths(merged));
    }

    [Fact]
    public void TheSameFileTwiceGivesItsPagesTwice()
    {
        var list = new MergeList();
        SourcePdf pdf = PdfLoader.Load("1.pdf", TestPdfs.Create(fileNumber: 1, pageCount: 2)).Pdf!;
        list.Add(pdf);
        list.Add(pdf);

        byte[] merged = DocumentMerger.Merge(list);

        Assert.Equal([101, 102, 101, 102], TestPdfs.ReadPageWidths(merged));
    }

    [Fact]
    public void AFileWithOnlyAnOwnerPasswordCanBeMerged()
    {
        var list = new MergeList();
        list.Add(PdfLoader.Load("form.pdf", TestPdfs.CreateWithOwnerPasswordOnly()).Pdf!);

        byte[] merged = DocumentMerger.Merge(list);

        Assert.Equal([101], TestPdfs.ReadPageWidths(merged));
    }

    [Fact]
    public void TheMergedFileCanBeLoadedAgain()
    {
        byte[] merged = DocumentMerger.Merge(CreateList(2, 2));

        PdfLoadResult result = PdfLoader.Load("merged.pdf", merged);

        Assert.True(result.Succeeded);
        Assert.Equal(4, result.Pdf!.PageCount);
    }

    [Fact]
    public void AListWithoutSelectedPagesCannotBeMerged()
    {
        Assert.Throws<InvalidOperationException>(() => DocumentMerger.Merge(new MergeList()));
    }
}
