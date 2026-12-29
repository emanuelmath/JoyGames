(function (window, document) {
    "use strict";

    window.JoyGames = window.JoyGames || {};

    var VALID_TYPES = {
        success: "success",
        error: "error",
        warning: "warning",
        info: "info"
    };

    var reducedMotion =
        window.matchMedia &&
        window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    if (window.toastr) {
        window.toastr.options = {
            closeButton: true,
            progressBar: true,
            newestOnTop: true,
            preventDuplicates: true,
            escapeHtml: true,
            positionClass: "toast-bottom-right",
            timeOut: 4000,
            extendedTimeOut: 1500,
            showDuration: reducedMotion ? 0 : 200,
            hideDuration: reducedMotion ? 0 : 180
        };
    }

    function show(type, message, title) {
        if (!message) {
            return;
        }

        var normalizedType = VALID_TYPES[type] || "info";
        if (window.toastr && typeof window.toastr[normalizedType] === "function") {
            window.toastr[normalizedType](message, title || "");
        }
    }

    function readServerFlashMessage() {
        var flashElement = document.getElementById("jg-server-flash");
        if (!flashElement) {
            return;
        }

        var type = flashElement.dataset.type || "info";
        var message = flashElement.dataset.message || "";
        show(type, message);
    }

    document.addEventListener("DOMContentLoaded", readServerFlashMessage);

    window.JoyGames.notify = {
        success: function (message, title) {
            show("success", message, title);
        },
        error: function (message, title) {
            show("error", message, title);
        },
        warning: function (message, title) {
            show("warning", message, title);
        },
        info: function (message, title) {
            show("info", message, title);
        }
    };
})(window, document);