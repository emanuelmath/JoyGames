(function (window, document) {
    "use strict";

    function initContactsAdmin() {
        var table = document.getElementById("jgContactsTable");
        var modalEl = document.getElementById("jgContactDetailModal");
        var emailEl = document.getElementById("jgContactModalEmail");
        var dateEl = document.getElementById("jgContactModalDate");
        var messageEl = document.getElementById("jgContactModalMessage");

        if (!table) {
            return;
        }

        table.addEventListener("click", function (event) {
            var readBtn = event.target.closest("[data-jg-read-contact]");
            if (readBtn && modalEl) {
                emailEl.textContent = readBtn.getAttribute("data-contact-email") || "";
                dateEl.textContent = readBtn.getAttribute("data-contact-date") || "";
                messageEl.textContent = readBtn.getAttribute("data-contact-message") || "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
                return;
            }

            var answerBtn = event.target.closest("[data-jg-answer-contact]");
            if (answerBtn) {
                var contactId = answerBtn.getAttribute("data-contact-id");
                var answerUrl = answerBtn.getAttribute("data-answer-url");

                if (!contactId || !answerUrl) {
                    return;
                }

                answerBtn.disabled = true;

                window.JoyGames.http
                    .postJson(answerUrl, { id: contactId })
                    .then(function (data) {
                        var row = answerBtn.closest("tr");
                        if (row) {
                            var badge = row.querySelector("[data-jg-contact-state]");
                            if (badge) {
                                badge.className = "jg-badge jg-badge-success";
                                badge.textContent = "Respondido";
                            }
                        }
                        answerBtn.remove();
                        window.JoyGames.notify.success((data && data.message) || "Mensaje marcado como respondido.");
                    })
                    .catch(function (error) {
                        answerBtn.disabled = false;
                        window.JoyGames.notify.error(error.message || "No se pudo actualizar el estado.");
                    });
            }
        });
    }

    document.addEventListener("DOMContentLoaded", initContactsAdmin);
})(window, document);