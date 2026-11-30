(function (window) {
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
        if (window.toastr && typeof window.toastr[type] === "function") {
            window.toastr[type](message, title || "");
        }
    }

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
})(window);