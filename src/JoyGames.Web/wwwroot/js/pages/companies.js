(function (window, document) {
    "use strict";

    function createActionButton(cssClass, titleText, ariaLabel, iconClass, dataAttrs) {
        var button = document.createElement("button");
        button.type = "button";
        button.className = cssClass;
        button.title = titleText;
        button.setAttribute("aria-label", ariaLabel);

        Object.keys(dataAttrs).forEach(function (key) {
            button.setAttribute(key, dataAttrs[key]);
        });

        var icon = document.createElement("i");
        icon.className = iconClass;
        icon.setAttribute("aria-hidden", "true");
        button.appendChild(icon);

        return button;
    }

    function buildCompanyRow(item, deleteUrl) {
        var tr = document.createElement("tr");
        tr.setAttribute("data-company-row-id", String(item.id));

        var idTd = document.createElement("td");
        idTd.textContent = String(item.id);

        var nameTd = document.createElement("td");
        nameTd.className = "fw-semibold";
        nameTd.textContent = item.name;

        var countryTd = document.createElement("td");
        countryTd.textContent = item.country;

        var countTd = document.createElement("td");
        var badge = document.createElement("span");
        badge.className = "jg-badge jg-badge-neutral";
        badge.textContent = String(item.gameCount);
        countTd.appendChild(badge);

        var actionsTd = document.createElement("td");
        var wrapper = document.createElement("div");
        wrapper.className = "jg-table-actions";

        wrapper.appendChild(
            createActionButton(
                "jg-btn jg-btn-ghost jg-btn-icon",
                "Editar",
                "Editar " + item.name,
                "fa-solid fa-pen-to-square",
                {
                    "data-jg-edit-company": "",
                    "data-company-id": String(item.id),
                    "data-company-name": item.name,
                    "data-company-country": item.country
                }
            )
        );

        wrapper.appendChild(
            createActionButton(
                "jg-btn jg-btn-ghost jg-btn-icon jg-btn-icon-danger",
                "Eliminar",
                "Eliminar " + item.name,
                "fa-solid fa-trash",
                {
                    "data-jg-delete-company": "",
                    "data-company-id": String(item.id),
                    "data-company-name": item.name,
                    "data-delete-url": deleteUrl
                }
            )
        );

        actionsTd.appendChild(wrapper);
        tr.appendChild(idTd);
        tr.appendChild(nameTd);
        tr.appendChild(countryTd);
        tr.appendChild(countTd);
        tr.appendChild(actionsTd);

        return tr;
    }

    function initCompaniesPage() {
        var modalEl = document.getElementById("jgCompanyModal");
        var form = document.getElementById("jgCompanyForm");
        var errorBox = document.getElementById("jgCompanyFormError");
        var submitBtn = document.getElementById("jgCompanySubmitBtn");
        var titleEl = document.getElementById("jgCompanyModalTitle");
        var idInput = document.getElementById("CompanyId");
        var nameInput = document.getElementById("CompanyName");
        var countryInput = document.getElementById("CompanyCountry");
        var createBtn = document.getElementById("jgNewCompanyBtn");
        var table = document.getElementById("jgCompaniesTable");
        var activeRow = null;

        function clearError() {
            if (errorBox) {
                errorBox.textContent = "";
                errorBox.classList.add("d-none");
            }
        }

        function showError(message) {
            if (errorBox) {
                errorBox.textContent = message;
                errorBox.classList.remove("d-none");
            } else if (window.JoyGames && window.JoyGames.notify) {
                window.JoyGames.notify.error(message);
            }
        }

        function getDataTable() {
            return window.JoyGames && window.JoyGames.datatable
                ? window.JoyGames.datatable.getInstance(table)
                : null;
        }

        if (createBtn && modalEl) {
            createBtn.addEventListener("click", function () {
                activeRow = null;
                clearError();
                titleEl.textContent = "Nueva compañía";
                idInput.value = "0";
                nameInput.value = "";
                countryInput.value = "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
            });
        }

        if (form && modalEl) {
            form.addEventListener("submit", function (event) {
                event.preventDefault();
                clearError();

                var name = nameInput.value.trim();
                var country = countryInput.value.trim();

                if (!name || name.length > 100) {
                    showError("El nombre de la compañía es obligatorio y no puede superar 100 caracteres.");
                    nameInput.focus();
                    return;
                }

                if (!country || country.length > 80) {
                    showError("El país es obligatorio y no puede superar 80 caracteres.");
                    countryInput.focus();
                    return;
                }

                submitBtn.disabled = true;

                var payload = {
                    id: parseInt(idInput.value || "0", 10),
                    name: name,
                    country: country
                };

                window.JoyGames.http
                    .postJson(form.action, payload)
                    .then(function (data) {
                        var item = data && data.item;
                        var dt = getDataTable();
                        var deleteUrl = (table && table.getAttribute("data-delete-url")) || "";

                        if (item) {
                            if (data.isNew || !activeRow) {
                                var newRow = buildCompanyRow(item, deleteUrl);
                                if (dt) {
                                    dt.row.add(newRow).draw(false);
                                } else if (table && table.tBodies[0]) {
                                    table.tBodies[0].appendChild(newRow);
                                }
                            } else {
                                activeRow.cells[1].textContent = item.name;
                                activeRow.cells[2].textContent = item.country;

                                var editBtn = activeRow.querySelector("[data-jg-edit-company]");
                                var delBtn = activeRow.querySelector("[data-jg-delete-company]");

                                if (editBtn) {
                                    editBtn.setAttribute("data-company-name", item.name);
                                    editBtn.setAttribute("data-company-country", item.country);
                                    editBtn.setAttribute("aria-label", "Editar " + item.name);
                                }

                                if (delBtn) {
                                    delBtn.setAttribute("data-company-name", item.name);
                                    delBtn.setAttribute("aria-label", "Eliminar " + item.name);
                                }

                                if (dt) {
                                    dt.row(activeRow).invalidate().draw(false);
                                }
                            }
                        }

                        window.bootstrap.Modal.getOrCreateInstance(modalEl).hide();
                        window.JoyGames.notify.success((data && data.message) || "Compañía guardada.");
                    })
                    .catch(function (error) {
                        showError((error && error.message) || "No se pudo guardar la compañía.");
                    })
                    .finally(function () {
                        submitBtn.disabled = false;
                    });
            });
        }

        if (!table) {
            return;
        }

        table.addEventListener("click", function (event) {
            var editBtn = event.target.closest("[data-jg-edit-company]");
            if (editBtn && modalEl) {
                activeRow = editBtn.closest("tr");
                clearError();
                titleEl.textContent = "Editar compañía";
                idInput.value = editBtn.getAttribute("data-company-id") || "0";
                nameInput.value = editBtn.getAttribute("data-company-name") || "";
                countryInput.value = editBtn.getAttribute("data-company-country") || "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
                return;
            }

            var deleteBtn = event.target.closest("[data-jg-delete-company]");
            if (!deleteBtn) {
                return;
            }

            var companyId = parseInt(deleteBtn.getAttribute("data-company-id") || "0", 10);
            var companyName = deleteBtn.getAttribute("data-company-name") || "esta compañía";
            var deleteUrl = deleteBtn.getAttribute("data-delete-url");

            if (!companyId || !deleteUrl) {
                return;
            }

            window.JoyGames.confirm({
                title: "Eliminar compañía",
                message: "¿Seguro que deseas eliminar \"" + companyName + "\"?",
                detail: "Si tiene videojuegos asociados, el sistema impedirá borrarla.",
                confirmText: "Sí, eliminar",
                cancelText: "Cancelar",
                tone: "danger"
            }).then(function (confirmed) {
                if (!confirmed) {
                    return;
                }

                deleteBtn.disabled = true;

                window.JoyGames.http
                    .postJson(deleteUrl, { id: companyId })
                    .then(function (data) {
                        window.JoyGames.datatable.removeRow(table, deleteBtn.closest("tr"));
                        window.JoyGames.notify.success((data && data.message) || "Compañía eliminada.");
                    })
                    .catch(function (error) {
                        deleteBtn.disabled = false;
                        window.JoyGames.notify.error((error && error.message) || "No se pudo eliminar la compañía.");
                    });
            });
        });
    }

    document.addEventListener("DOMContentLoaded", initCompaniesPage);
})(window, document);