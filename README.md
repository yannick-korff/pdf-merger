# PDF Merger

PDF Merger combines several PDF files into one. It is written in C# with Blazor WebAssembly and runs entirely in the browser. The files are read, merged and saved on the own computer, so no file is ever uploaded to a server.

**Live version:** https://yannick-korff.github.io/pdf-merger/

In the following, the functions, the handling of the files and the structure of the project are described. The last sections explain how the project is built and where its limits are.

## Functions

The following table gives an overview of the functions.

| Function | Description |
|---|---|
| Choose files | PDF files are added by dropping them onto the drop zone or by choosing them in the file dialog. Several files can be added at once, and the same file can be added twice. |
| Check files | Every file is read once when it is added. A file that is not a PDF, that is damaged, protected with a password, empty or larger than 100 MB is reported in the status line and not added. |
| Change the order | The order of the merged file is the order of the list. It is changed by drag and drop with the mouse or with the buttons ↑ and ↓. |
| Leave out pages | The button `pages` shows one button per page. A click leaves the page out, and a second click keeps it again. A removed page is crossed out. |
| Merge and save | The selected pages of all files are copied into one new PDF, which the browser saves under the given file name. Characters that Windows does not allow in file names are removed, and `.pdf` is added if it is missing. |

### Keyboard and screen readers

All functions work with the keyboard alone. The drop zone is a normal file field and opens the file dialog with Enter or Space. Since drag and drop needs a mouse, the buttons ↑ and ↓ offer the same with the keyboard and on touch screens.

Every change is announced in a status line with `role="status"`, for example "b.pdf moved to position 1 of 3." or "Page 2 of a.pdf is left out. Kept: 2 of 3 pages." The buttons of an entry carry the file name in their label, like "Remove a.pdf", because every entry has the same buttons.

A button that has no effect at the moment, like ↑ on the first entry, is marked with `aria-disabled` instead of `disabled`. A disabled button would lose the keyboard focus as soon as its entry reaches the top. For the same reason, the focus moves to the next entry after a removal, so several files can be removed in a row.

## Privacy

The app is a set of static files on GitHub Pages. After it is loaded, it sends nothing to a server. The files are processed in three steps:

1. **Reading:** The browser reads the chosen files from the disk and hands them to the app in the same tab.
2. **Merging:** PDFsharp copies the selected pages into a new document. This runs as WebAssembly in the browser tab.
3. **Saving:** The merged file is turned into a Blob in the memory of the browser and saved through a temporary link. This is the only step that needs JavaScript.

The files are only held in the memory of the tab. Closing or reloading the tab removes them.

## Project structure

The handling of the PDF files is separated from the user interface and placed in its own class library. This serves testability, maintainability and reusability, because the logic can be tested without a browser.

```
src/
  PdfMerger.Core/           logic only, no user interface
    Documents/              reading and checking a file, the reasons for a rejected file
    Merging/                list of files with their order and pages, merging, output file name
  PdfMerger.Web/            Blazor WebAssembly user interface
    Documents/              list of files, page selection
    Downloads/              saving the merged file through the script
    Files/                  drop zone and reading the chosen files, size limit
    Messages/               texts of the status line
    Layout/, Pages/         page frame and start page
    wwwroot/                own styles, the script and index.html
tests/
  PdfMerger.Core.Tests/     xUnit tests of reading, ordering and merging
  PdfMerger.Web.Tests/      bUnit tests that use the page like a user
.github/workflows/          runs the tests, then publishes the app to GitHub Pages
```

The folders of PdfMerger.Core share the namespace `PdfMerger.Core`, because the classes are always used together. In PdfMerger.Web, every folder is its own namespace.

The class `MergeList` holds the whole state: the files, their order and the removed pages. The user interface only shows this list and calls its methods. So the behavior is tested in PdfMerger.Core, and the components stay short.

### PDF library

The PDF files are processed with [PDFsharp](https://www.pdfsharp.com/) in version 6.2.4. A first test confirmed that PDFsharp reads and writes PDF files in Blazor WebAssembly without changes, so no JavaScript library like pdf-lib is needed.

Version 6.2.4 is the last version under the MIT License. From version 6.5.0 on, PDFsharp is licensed under the AGPL and checks for a license at runtime, which makes it fail in this app. The version is therefore fixed and must not be updated without checking the license first.

PDFsharp brings version 8.0.1 of `System.Security.Cryptography.Pkcs`, which has known security vulnerabilities. A direct reference in PdfMerger.Core replaces it with a fixed version.

### JavaScript

Blazor does everything in C# except three things, which are done in `wwwroot/js/pdf-merger.js`:

- **Saving:** Blazor cannot save a file. The script turns the bytes into a Blob and saves it.
- **Dragging in Firefox:** Firefox only starts to drag an element if the drag carries some data. Blazor cannot set this data.
- **Drops next to the drop zone:** A PDF dropped somewhere else on the page would be opened by the browser and replace the app. The script prevents this.

The script gets a fingerprint in its file name, like the files of Blazor itself. After a deploy, the browser therefore never mixes an old script from its cache with the new C# code.

### Style

The look comes from the shared [terminal style](https://github.com/yannick-korff/terminal-style), which other apps like [RF EMC Calc](https://github.com/yannick-korff/rf-emc-calc) use as well. `index.html` loads it from a fixed address before the own style sheet:

```html
<link rel="stylesheet" href="https://yannick-korff.github.io/terminal-style/v1/terminal.css" />
<link rel="stylesheet" href="css/app.css" />
```

The shared style sets the colors of both themes, the font, the cards, the fields, the buttons, the messages and the touch rules. `wwwroot/css/app.css` only holds what no other app needs: the width of the page, the drop zone, the list of files and the page selection. It uses the shared variables like `var(--accent)`, so a change of the colors also reaches these parts.

A change of the shared style therefore reaches this app without a new build, after up to 10 minutes. The rules for such changes are described in the README of the terminal style.

## Development

The .NET 10 SDK is needed, in the version from `global.json` or a newer patch of it. The build on GitHub uses the same version. The app is started locally with:

```bash
dotnet run --project src/PdfMerger.Web
```

The shared style is loaded from GitHub Pages, so the app needs an internet connection to look right. Without it, the app works, but shows the default style of the browser.

The unit tests are run with:

```bash
dotnet test PdfMerger.slnx
```

The tests need no PDF files in the repository. They create small PDF files with PDFsharp, in which every page has its own width: page 3 of file 2 is 203 points wide. After the merge, the widths show exactly from which file and page each page comes. Thus, the tests check the order and the removed pages without having to read any text.

A second test project renders the page with bUnit, chooses files in the file field, clicks the buttons and takes the merged file from the call of the download script.

## Deployment

Every push to the branch main runs the unit tests. If all tests pass, the app is built and published to GitHub Pages. Pull requests are tested, but not published.

The workflow is defined in `.github/workflows/pages.yml`. For the first deployment, GitHub Pages has to be enabled once in the repository under **Settings → Pages → Source: GitHub Actions**.

## Limitations

The merger copies whole pages. Everything that belongs to the document as a whole and not to a single page is lost.

- **Bookmarks:** The bookmarks (outlines) of the files are not copied.
- **Forms:** Form fields can lose their function, especially if two files contain fields with the same name.
- **Links between pages:** Links to other pages of the same file can point to the wrong page or nowhere as soon as pages are removed or the order is changed. Links to web pages keep working.
- **Passwords:** Files that can only be opened with a password are rejected. Files that everybody can open, but whose owner forbids changes, are accepted.
- **Page preview:** The pages are shown as numbers without a preview. A preview would need pdf.js, a large JavaScript library.
- **Size:** Every file may have up to 100 MB. All files and the merged file are held in the memory of the browser tab at the same time, so very large files can exceed the memory, especially on phones.
- **Unused parts of PDFsharp:** PDFsharp brings some assemblies that the merger does not use, for example for charts and barcodes. They add about 320 KB to the first visit. Full trimming would remove them, but PDFsharp reads parts of the PDF structure by reflection, which trimming could break unnoticed.

## License

The project is published under the MIT License (see [LICENSE](LICENSE)). PDFsharp 6.2.4 is published under the MIT License as well.
