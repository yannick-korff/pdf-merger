using AngleSharp.Dom;
using Bunit;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using PdfMerger.Web.Pages;

namespace PdfMerger.Web.Tests;

/// <summary>
/// Renders the whole page and uses it like a user: files are chosen in the file field,
/// buttons are clicked and the merged file is taken from the call of the download script.
/// </summary>
public class HomeTests : BunitContext
{
    public HomeTests()
    {
        // The file field and the focus after a removal call Blazor's own scripts, which need no answer in a test.
        JSInterop.Mode = JSRuntimeMode.Loose;
        Services.AddScoped<FileDownloader>();
    }

    private IRenderedComponent<Home> RenderWithFiles(params InputFileContent[] files)
    {
        IRenderedComponent<Home> page = Render<Home>();
        page.FindComponent<InputFile>().UploadFiles(files);
        page.WaitForAssertion(() => Assert.NotEmpty(page.Find("[role=status]").TextContent));
        return page;
    }

    private static InputFileContent Pdf(string fileName, int fileNumber, int pageCount)
    {
        return InputFileContent.CreateFromBinary(
            TestPdfs.Create(fileNumber, pageCount), fileName, contentType: "application/pdf");
    }

    private static List<string> FileNames(IRenderedComponent<Home> page)
    {
        return page.FindAll(".document-name").Select(element => element.TextContent).ToList();
    }

    private static IElement Button(IRenderedComponent<Home> page, string label)
    {
        return page.Find($"button[aria-label='{label}']");
    }

    [Fact]
    public void AnEmptyPageCannotMerge()
    {
        IRenderedComponent<Home> page = Render<Home>();

        Assert.Contains("No files yet", page.Find(".empty-list").TextContent);
        Assert.Equal("Nothing to merge yet.", page.Find(".summary").TextContent);
        Assert.True(page.Find(".button.primary").HasAttribute("disabled"));
    }

    [Fact]
    public void ChosenFilesAreListedInOrderWithTheirPages()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 3), Pdf("b.pdf", 2, 1));

        Assert.Equal(["a.pdf", "b.pdf"], FileNames(page));
        Assert.Equal(["3 pages", "1 page"], page.FindAll(".document-pages").Select(element => element.TextContent));
        Assert.Equal("Added 2 files with 4 pages.", page.Find("[role=status]").TextContent);
        Assert.Equal("2 files, 4 pages", page.Find(".summary").TextContent);
        Assert.False(page.Find(".button.primary").HasAttribute("disabled"));
    }

    [Fact]
    public void ARejectedFileIsReportedAndNotListed()
    {
        InputFileContent textFile = InputFileContent.CreateFromText("hello", "notes.txt");

        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 2), textFile);

        Assert.Equal(["a.pdf"], FileNames(page));
        Assert.Equal("Added 1 file with 2 pages. notes.txt is not a PDF file.", page.Find("[role=status]").TextContent);
        // In the shared style, a message without a variant is an error. A normal message is "message info".
        Assert.DoesNotContain("info", page.Find("[role=status]").ClassList);
    }

    [Fact]
    public void TheStatusLineIsAStatusRegionForScreenReaders()
    {
        IRenderedComponent<Home> page = Render<Home>();

        Assert.Single(page.FindAll("[role=status]"));
        Assert.Contains("message", page.Find("[role=status]").ClassList);
    }

    [Fact]
    public void TheArrowButtonsChangeTheOrder()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 1), Pdf("b.pdf", 2, 1), Pdf("c.pdf", 3, 1));

        Button(page, "Move a.pdf down").Click();
        Button(page, "Move c.pdf up").Click();

        Assert.Equal(["b.pdf", "c.pdf", "a.pdf"], FileNames(page));
        Assert.Equal("c.pdf moved to position 2 of 3.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void TheFirstEntryCannotMoveUpButKeepsItsButton()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 1), Pdf("b.pdf", 2, 1));

        IElement moveUp = Button(page, "Move a.pdf up");
        moveUp.Click();

        Assert.Equal("true", moveUp.GetAttribute("aria-disabled"));
        Assert.False(moveUp.HasAttribute("disabled"));
        Assert.Equal(["a.pdf", "b.pdf"], FileNames(page));
    }

    [Fact]
    public void DragAndDropMovesTheEntryToThePlaceOfTheTarget()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 1), Pdf("b.pdf", 2, 1), Pdf("c.pdf", 3, 1));

        page.FindAll(".document")[0].DragStart();
        page.FindAll(".document")[2].DragOver();
        Assert.Contains("drop-after", page.FindAll(".document")[2].ClassList);

        page.FindAll(".document")[2].Drop();

        Assert.Equal(["b.pdf", "c.pdf", "a.pdf"], FileNames(page));
        Assert.Equal("a.pdf moved to position 3 of 3.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void ADropWithoutDraggedEntryChangesNothing()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 1), Pdf("b.pdf", 2, 1));

        page.FindAll(".document")[1].Drop();

        Assert.Equal(["a.pdf", "b.pdf"], FileNames(page));
    }

    [Fact]
    public void ALeftOutPageIsShownAndCounted()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 3));

        IElement pagesButton = Button(page, "Pages of a.pdf");
        pagesButton.Click();
        Assert.Equal("true", pagesButton.GetAttribute("aria-expanded"));

        Button(page, "Page 2").Click();

        IElement pageTwo = Button(page, "Page 2");
        Assert.Equal("false", pageTwo.GetAttribute("aria-pressed"));
        Assert.Contains("removed", pageTwo.ClassList);
        Assert.Equal("2 of 3 pages", page.Find(".document-pages").TextContent);
        Assert.Equal("1 file, 2 of 3 pages", page.Find(".summary").TextContent);
        Assert.Equal("Page 2 of a.pdf is left out. Kept: 2 of 3 pages.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void WithAllPagesLeftOutNothingCanBeMerged()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 1));

        Button(page, "Pages of a.pdf").Click();
        Button(page, "Page 1").Click();

        Assert.True(page.Find(".button.primary").HasAttribute("disabled"));
    }

    [Fact]
    public void MergeDownloadsTheKeptPagesInTheShownOrder()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 3), Pdf("b.pdf", 2, 2));
        Button(page, "Move b.pdf up").Click();
        Button(page, "Pages of a.pdf").Click();
        Button(page, "Page 1").Click();
        page.Find("input[type=text]").Change("report: final");

        page.Find(".button.primary").Click();
        WaitForMerge(page);

        JSRuntimeInvocation download = JSInterop.VerifyInvoke(FileDownloader.ScriptFunction);
        byte[] merged = ReadStream(download.Arguments[1]);

        Assert.Equal("report final.pdf", download.Arguments[0]);
        Assert.Equal([201, 202, 102, 103], TestPdfs.ReadPageWidths(merged));
        Assert.Equal("Merged 4 pages from 2 files into report final.pdf.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void AFileWithAllPagesLeftOutIsNotCountedAsMerged()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 1), Pdf("b.pdf", 2, 2));
        Button(page, "Pages of a.pdf").Click();
        Button(page, "Page 1").Click();

        page.Find(".button.primary").Click();
        WaitForMerge(page);

        Assert.Equal("Merged 2 pages from 1 file into merged.pdf.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void RemoveTakesOutOneFileAndRemoveAllTakesOutEvery()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 1), Pdf("b.pdf", 2, 1), Pdf("c.pdf", 3, 1));

        Button(page, "Remove b.pdf").Click();
        Assert.Equal(["a.pdf", "c.pdf"], FileNames(page));
        Assert.Equal("Removed b.pdf.", page.Find("[role=status]").TextContent);

        page.FindAll(".button").Single(button => button.TextContent.Trim() == "remove all").Click();
        Assert.Empty(FileNames(page));
        Assert.Equal("Removed all files.", page.Find("[role=status]").TextContent);
    }

    [Fact]
    public void EveryButtonHasANameForScreenReaders()
    {
        IRenderedComponent<Home> page = RenderWithFiles(Pdf("a.pdf", 1, 2));
        Button(page, "Pages of a.pdf").Click();

        foreach (IElement button in page.FindAll("button"))
        {
            string name = button.GetAttribute("aria-label") ?? button.TextContent.Trim();
            Assert.False(string.IsNullOrWhiteSpace(name), button.OuterHtml);
        }
    }

    /// <summary>The merge pauses shortly so the browser can draw "merging …", so the test waits for its end.</summary>
    private static void WaitForMerge(IRenderedComponent<Home> page)
    {
        page.WaitForAssertion(() => Assert.StartsWith("Merged", page.Find("[role=status]").TextContent));
    }

    /// <summary>
    /// The download takes the bytes as a stream. The stream is closed after the call,
    /// but a closed MemoryStream still gives its content.
    /// </summary>
    private static byte[] ReadStream(object? argument)
    {
        var reference = Assert.IsType<DotNetStreamReference>(argument);
        var stream = Assert.IsType<MemoryStream>(reference.Stream);
        return stream.ToArray();
    }
}
