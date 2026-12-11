(function (window, document) {
    "use strict";

    function normalizeYouTubeEmbedUrl(rawValue) {
        if (!rawValue) {
            return "";
        }

        var value = rawValue.trim();
        if (!value) {
            return "";
        }

        if (value.indexOf("https://www.youtube.com/embed/") === 0) {
            return value;
        }

        var videoId = "";

        try {
            var parsed = new URL(value);
            if (parsed.hostname.indexOf("youtu.be") !== -1) {
                videoId = parsed.pathname.replace("/", "").split("/")[0];
            } else if (parsed.hostname.indexOf("youtube.com") !== -1) {
                if (parsed.searchParams.get("v")) {
                    videoId = parsed.searchParams.get("v");
                } else if (parsed.pathname.indexOf("/shorts/") === 0) {
                    videoId = parsed.pathname.replace("/shorts/", "").split("/")[0];
                } else if (parsed.pathname.indexOf("/embed/") === 0) {
                    videoId = parsed.pathname.replace("/embed/", "").split("/")[0];
                }
            }
        } catch (e) {
            return value;
        }

        if (videoId) {
            return "https://www.youtube.com/embed/" + videoId;
        }

        return value;
    }

    function initGameForm() {
        var coverInput = document.getElementById("CoverFile");
        var imageUrlInput = document.getElementById("ImageUrl");
        var coverWrapper = document.getElementById("jgCoverPreviewWrapper");
        var coverImg = document.getElementById("jgCoverPreviewImg");
        var trailerInput = document.getElementById("TrailerUrl");
        var trailerBox = document.getElementById("jgTrailerPreviewBox");

        function updateCoverPreview(src) {
            if (!coverWrapper || !coverImg) {
                return;
            }

            if (!src) {
                coverImg.removeAttribute("src");
                coverImg.classList.add("d-none");
                coverWrapper.classList.add("is-broken");
                return;
            }

            coverImg.src = src;
            coverImg.classList.remove("d-none");
            coverWrapper.classList.remove("is-broken");
        }

        function updateTrailerPreview() {
            if (!trailerInput || !trailerBox) {
                return;
            }

            var normalized = normalizeYouTubeEmbedUrl(trailerInput.value);
            if (normalized !== trailerInput.value) {
                trailerInput.value = normalized;
            }

            trailerBox.textContent = "";

            if (normalized.indexOf("https://www.youtube.com/embed/") === 0 && normalized.length > 30) {
                var iframe = document.createElement("iframe");
                iframe.src = normalized;
                iframe.title = "Vista previa del tráiler";
                iframe.allow = "accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture";
                iframe.referrerPolicy = "strict-origin-when-cross-origin";
                iframe.allowFullscreen = true;
                trailerBox.appendChild(iframe);
            } else {
                var span = document.createElement("span");
                span.textContent = "Pega un enlace de YouTube para previsualizar el tráiler.";
                trailerBox.appendChild(span);
            }
        }

        if (coverInput) {
            coverInput.addEventListener("change", function () {
                var file = coverInput.files && coverInput.files[0];
                if (!file) {
                    return;
                }
                var objectUrl = window.URL.createObjectURL(file);
                updateCoverPreview(objectUrl);
            });
        }

        if (imageUrlInput) {
            imageUrlInput.addEventListener("change", function () {
                if (!coverInput || !coverInput.files || coverInput.files.length === 0) {
                    updateCoverPreview(imageUrlInput.value.trim());
                }
            });
        }

        if (trailerInput) {
            trailerInput.addEventListener("change", updateTrailerPreview);
            trailerInput.addEventListener("blur", updateTrailerPreview);
            updateTrailerPreview();
        }
    }

    document.addEventListener("DOMContentLoaded", initGameForm);
})(window, document);