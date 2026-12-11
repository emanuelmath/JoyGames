(function (window, document) {
    "use strict";

    function initCompaniesPage() {
        var modalEl = document.getElementById("jgCompanyModal");
        var titleEl = document.getElementById("jgCompanyModalTitle");
        var idInput = document.getElementById("CompanyId");
        var nameInput = document.getElementById("CompanyName");
        var countryInput = document.getElementById("CompanyCountry");
        var createBtn = document.getElementById("jgNewCompanyBtn");
        var table = document.getElementById("jgCompaniesTable");

        if (createBtn && modalEl) {
            createBtn.addEventListener("click", function () {
                titleEl.textContent = "Nueva compañía";
                idInput.value = "0";
                nameInput.value = "";
                countryInput.value = "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
            });
        }

        if (!table) {
            return;
        }

        table.addEventListener("click", function (event) {
            var editBtn = event.target.closest("[data-jg-edit-company]");
            if (editBtn && modalEl) {
                titleEl.textContent = "Editar compañía";
                idInput.value = editBtn.getAttribute("data-company-id") || "0";
                nameInput.value = editBtn.getAttribute("data-company-name") || "";
                countryInput.value = editBtn.getAttribute("data-company-country") || "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
                return;
            }

            var deleteBtn = event.target.closest("[data-jg-delete-company]");
            if (deleteBtn) {
                var companyId = parseInt(deleteBtn.getAttribute("data-company-id") || "0", 10);
                var companyName = deleteBtn.getAttribute("data-company-name") || "esta compañía";
                var deleteUrl = deleteBtn.getAttribute("data-delete-url");

                if (!companyId || !deleteUrl) {
                    return;
                }

                if (!window.confirm("¿Eliminar la compañía \"" + companyName + "\"?")) {
                    return;
                }

                deleteBtn.disabled = true;

                window.JoyGames.http
                    .postJson(deleteUrl, { id: companyId })
                    .then(function (data) {
                        var row = deleteBtn.closest("tr");
                        if (row) {
                            row.remove();
                        }
                        window.JoyGames.notify.success((data && data.message) || "Compañía eliminada.");
                    })
                    .catch(function (error) {
                        deleteBtn.disabled = false;
                        window.JoyGames.notify.error(error.message || "No se pudo eliminar la compañía.");
                    });
            }
        });
    }

    document.addEventListener("DOMContentLoaded", initCompaniesPage);
})(window, document);