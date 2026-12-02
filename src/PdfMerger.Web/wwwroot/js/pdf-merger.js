/*
 * The only script of the app. It covers the three things that Blazor cannot do on its own.
 * Everything else, including reading the files and drag and drop in the list, is done in C#.
 */
(function () {
    /*
     * Saves the merged file. C# hands over the bytes as a stream, the browser turns them into a Blob
     * in its own memory and saves it through a temporary link. Nothing is sent to a server.
     */
    async function downloadFile(fileName, streamReference) {
        const buffer = await streamReference.arrayBuffer();
        const blob = new Blob([buffer], { type: "application/pdf" });
        const address = URL.createObjectURL(blob);

        const link = document.createElement("a");
        link.href = address;
        link.download = fileName;
        document.body.appendChild(link);
        link.click();
        link.remove();

        // Some browsers only start to save after the click has been handled.
        // The address is therefore released later, and the memory of the Blob with it.
        setTimeout(() => URL.revokeObjectURL(address), 10000);
    }

    function isInFileList(target) {
        return target instanceof Element && target.closest(".document-list") !== null;
    }

    function isFileField(target) {
        return target instanceof HTMLInputElement && target.type === "file";
    }

    /*
     * Firefox only starts to drag an element if the drag carries some data.
     * Blazor cannot set this data, so it is done here for the entries of the file list.
     */
    document.addEventListener("dragstart", event => {
        if (isInFileList(event.target)) {
            event.dataTransfer.effectAllowed = "move";
            event.dataTransfer.setData("text/plain", "");
        }
    });

    /*
     * A PDF that is dropped next to the drop zone would be opened by the browser itself.
     * It would replace the app, and all chosen files would be lost. So drops are only allowed
     * on the file fields, which includes the drop zone, and on the file list for the order.
     */
    function acceptsDrop(target) {
        return isFileField(target) || isInFileList(target);
    }

    window.addEventListener("dragover", event => {
        if (!acceptsDrop(event.target)) {
            event.preventDefault();
            event.dataTransfer.dropEffect = "none";
        }
    });

    window.addEventListener("drop", event => {
        if (!acceptsDrop(event.target)) {
            event.preventDefault();
        }
    });

    window.pdfMerger = { downloadFile };
})();
