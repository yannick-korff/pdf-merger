# PDF Merger

PDF Merger combines several PDF files into one. It runs in your browser and needs no installation or account. Your files are never uploaded. They are read and merged in the browser tab and are gone when you close it.

**Open the app:** https://yannick-korff.github.io/pdf-merger/

## How to use

1. Drop your PDF files onto the field, or click it to choose them.
2. Change the order by dragging the files or with the buttons ↑ and ↓.
3. To leave out pages, click `pages` and then the pages you do not need. Click a page again to keep it.
4. Enter a file name and click `merge and save`. The file lands in the download folder of your browser.

Everything also works with the keyboard alone, and every change is read out by screen readers.

## When a file is rejected

| Message | What you can do |
|---|---|
| is protected with a password | Open the file with the password and save it again without one. |
| is damaged and cannot be read | Open it in a PDF viewer and print it to a new PDF. |
| is larger than 100 MB | Split the file first. |

## What gets lost

The merger copies whole pages. Bookmarks are not copied, form fields may stop working, and links to other pages of the same file may point to the wrong page. Links to websites keep working.

## For developers

How the app is built, tested and deployed is described in [DEVELOPMENT.md](DEVELOPMENT.md).

## License

MIT License, see [LICENSE](LICENSE).
