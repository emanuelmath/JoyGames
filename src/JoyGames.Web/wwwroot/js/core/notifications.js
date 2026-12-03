(function (window, document) {
    "use strict";

    window.JoyGames = window.JoyGames || {};

    if (window.toastr) {
        window.toastr.options = {
            closeButton: true,
            progressBar: true,
            newestOnTop: true,
            preventDuplicates: true,
            escapeHtml: true,
            positionClass: "toast-bottom-right",
            timeOut: 4000
        };
    }

    function show(type, message, title) {
        if (!message) {
            return;
        }

        if (window.toastr && typeof window.toastr[type] === "function") {
            window.toastr[type](message, title || "");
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