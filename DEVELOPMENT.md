# Development

PDF Merger is a Blazor WebAssembly app in C# and .NET 10. It is a set of static files on GitHub Pages and has no server.

## Build and test

The .NET 10 SDK is needed, in the version from `global.json` or a newer patch of it.

```bash
dotnet run --project src/PdfMerger.Web
dotnet test PdfMerger.slnx
```

The tests create small PDF files with PDFsharp, in which every page has its own width: page 3 of file 2 is 203 points wide. After a merge, the widths show from which file and page each page comes. A second test project renders the page with bUnit and uses it like a user.

## Structure

```
src/PdfMerger.Core/     reading, ordering and merging, no user interface
src/PdfMerger.Web/      Blazor user interface, one namespace per folder
tests/                  xUnit tests of the core, bUnit tests of the page
```

`MergeList` in PdfMerger.Core holds the whole state: the files, their order and the removed pages. The components only show it and call its methods.

## PDF library

The PDF files are processed with [PDFsharp](https://www.pdfsharp.com/) 6.2.4. This is the last version under the MIT License. From 6.5.0 on, PDFsharp is under the AGPL and checks for a license at runtime, which makes the app fail. **Do not update it without checking the license.**

A direct reference to `System.Security.Cryptography.Pkcs` replaces version 8.0.1, which PDFsharp brings and which has known vulnerabilities.

## JavaScript

`wwwroot/js/pdf-merger.js` does the three things Blazor cannot do: saving the merged file, starting a drag in Firefox and stopping the browser from opening a PDF that is dropped next to the drop zone. The file name gets a fingerprint, so a deploy never mixes an old script with new C# code.

## Style

The look comes from the shared [terminal style](https://github.com/yannick-korff/terminal-style), which `index.html` loads from GitHub Pages. `wwwroot/css/app.css` only holds the parts of this app. Without an internet connection, the app works but shows the default style of the browser.

## Deployment

Every push to main runs the tests and, if they pass, publishes the app to GitHub Pages (`.github/workflows/pages.yml`). Pull requests are only tested. For the first deployment, GitHub Pages has to be enabled under **Settings → Pages → Source: GitHub Actions**.

## Known limits

- **Memory:** All files and the merged file are held in the memory of the tab, so very large files can fail, especially on phones.
- **No preview:** Pages are shown as numbers. A preview would need pdf.js, a large JavaScript library.
- **Unused assemblies:** PDFsharp brings parts for charts and barcodes that add about 320 KB. Full trimming would remove them, but could break PDFsharp, which uses reflection.
