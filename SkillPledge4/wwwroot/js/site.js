// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

(() => {
    const copyButton = document.querySelector("[data-copy-project-link]");
    const shareButton = document.querySelector("[data-share-project]");
    const fallbackInput = document.querySelector("[data-share-fallback]");

    if (!copyButton || !fallbackInput) {
        return;
    }

    if (shareButton) {
        shareButton.hidden = typeof navigator.share !== "function";
    }

    let copyLabelTimeout;
    copyButton.addEventListener("click", async () => {
        const url = copyButton.dataset.shareUrl;

        try {
            if (!navigator.clipboard || typeof navigator.clipboard.writeText !== "function") {
                throw new Error("Clipboard access is unavailable.");
            }

            await navigator.clipboard.writeText(url);
            fallbackInput.hidden = true;
            copyButton.textContent = "Link copied";

            window.clearTimeout(copyLabelTimeout);
            copyLabelTimeout = window.setTimeout(() => {
                copyButton.textContent = "Copy link";
            }, 2000);
        } catch {
            window.clearTimeout(copyLabelTimeout);
            copyButton.textContent = "Copy link";
            fallbackInput.value = url;
            fallbackInput.hidden = false;
            fallbackInput.focus();
            fallbackInput.select();
        }
    });

    if (shareButton) {
        shareButton.addEventListener("click", async () => {
            try {
                await navigator.share({
                    title: shareButton.dataset.shareTitle,
                    url: shareButton.dataset.shareUrl
                });
            } catch (error) {
                if (error?.name !== "AbortError") {
                    console.error("Unable to share the project link.", error);
                }
            }
        });
    }
})();
