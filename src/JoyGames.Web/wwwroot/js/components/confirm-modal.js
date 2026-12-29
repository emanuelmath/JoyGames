(function (window, document) {
    "use strict";

    var TONE_CONFIG = {
        danger: {
            iconClass: "is-danger",
            glyphClass: "fa-solid fa-triangle-exclamation",
            buttonClass: "jg-btn jg-btn-danger"
        },
        warning: {
            iconClass: "is-warning",
            glyphClass: "fa-solid fa-circle-exclamation",
            buttonClass: "jg-btn jg-btn-warning"
        },
        info: {
            iconClass: "is-info",
            glyphClass: "fa-solid fa-circle-info",
            buttonClass: "jg-btn jg-btn-primary"
        }
    };

    function confirmAction(options) {
        var settings = options || {};
        var modalEl = document.getElementById("jgConfirmModal");

        if (!modalEl || !window.bootstrap || !window.bootstrap.Modal) {
            if (window.JoyGames && window.JoyGames.notify) {
                window.JoyGames.notify.error("No se pudo abrir la ventana de confirmación.");
            }
            return Promise.resolve(false);
        }

        var titleEl = document.getElementById("jgConfirmModalTitle");
        var messageEl = document.getElementById("jgConfirmModalMessage");
        var detailEl = document.getElementById("jgConfirmModalDetail");
        var iconEl = document.getElementById("jgConfirmModalIcon");
        var glyphEl = document.getElementById("jgConfirmModalIconGlyph");
        var cancelBtn = document.getElementById("jgConfirmModalCancel");
        var acceptBtn = document.getElementById("jgConfirmModalAccept");

        var tone = TONE_CONFIG[settings.tone] ? settings.tone : "danger";
        var toneStyle = TONE_CONFIG[tone];

        titleEl.textContent = settings.title || "Confirmar acción";
        messageEl.textContent = settings.message || "¿Deseas continuar con esta acción?";

        if (settings.detail) {
            detailEl.textContent = settings.detail;
            detailEl.classList.remove("d-none");
        } else {
            detailEl.textContent = "";
            detailEl.classList.add("d-none");
        }

        iconEl.className = "jg-confirm-icon " + toneStyle.iconClass;
        glyphEl.className = toneStyle.glyphClass;
        cancelBtn.textContent = settings.cancelText || "Cancelar";
        acceptBtn.textContent = settings.confirmText || "Confirmar";
        acceptBtn.className = toneStyle.buttonClass;

        var instance = window.bootstrap.Modal.getOrCreateInstance(modalEl);

        return new Promise(function (resolve) {
            var settled = false;

            function finish(result) {
                if (settled) {
                    return;
                }
                settled = true;
                acceptBtn.removeEventListener("click", onAccept);
                modalEl.removeEventListener("hidden.bs.modal", onHidden);
                modalEl.removeEventListener("shown.bs.modal", onShown);
                resolve(result);
            }

            function onAccept() {
                acceptBtn.removeEventListener("click", onAccept);
                instance.hide();
                finish(true);
            }

            function onHidden() {
                finish(false);
            }

            function onShown() {
                if (tone === "danger") {
                    cancelBtn.focus();
                } else {
                    acceptBtn.focus();
                }
            }

            acceptBtn.addEventListener("click", onAccept);
            modalEl.addEventListener("hidden.bs.modal", onHidden, { once: true });
            modalEl.addEventListener("shown.bs.modal", onShown, { once: true });
            instance.show();
        });
    }

    window.JoyGames = window.JoyGames || {};
    window.JoyGames.confirm = confirmAction;
})(window, document);