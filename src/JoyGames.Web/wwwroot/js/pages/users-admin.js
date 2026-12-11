(function (window, document) {
    "use strict";

    function initUsersAdmin() {
        var table = document.getElementById("jgUsersTable");
        var modalEl = document.getElementById("jgUserAccessModal");
        var idInput = document.getElementById("UserId");
        var nameLabel = document.getElementById("jgUserModalName");
        var roleSelect = document.getElementById("UserRole");
        var stateSelect = document.getElementById("UserState");

        if (!table || !modalEl) {
            return;
        }

        table.addEventListener("click", function (event) {
            var editBtn = event.target.closest("[data-jg-edit-user]");
            if (!editBtn) {
                return;
            }

            idInput.value = editBtn.getAttribute("data-user-id") || "";
            nameLabel.textContent = editBtn.getAttribute("data-user-name") || "";
            roleSelect.value = editBtn.getAttribute("data-user-role") || "4";
            stateSelect.value = editBtn.getAttribute("data-user-state") || "0";

            window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
        });
    }

    document.addEventListener("DOMContentLoaded", initUsersAdmin);
})(window, document);