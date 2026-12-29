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

    function buildCategoryRow(item, deleteUrl) {
        var tr = document.createElement("tr");
        tr.setAttribute("data-category-row-id", String(item.id));

        var idTd = document.createElement("td");
        idTd.textContent = String(item.id);

        var nameTd = document.createElement("td");
        nameTd.className = "fw-semibold";
        nameTd.textContent = item.name;

        var countTd = document.createElement("td");
        var badge = document.createElement("span");
        badge.className = "jg-badge jg-badge-category";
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
                    "data-jg-edit-category": "",
                    "data-category-id": String(item.id),
                    "data-category-name": item.name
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
                    "data-jg-delete-category": "",
                    "data-category-id": String(item.id),
                    "data-category-name": item.name,
                    "data-delete-url": deleteUrl
                }
            )
        );

        actionsTd.appendChild(wrapper);
        tr.appendChild(idTd);
        tr.appendChild(nameTd);
        tr.appendChild(countTd);
        tr.appendChild(actionsTd);

        return tr;
    }

    function initCategoriesPage() {
        var modalEl = document.getElementById("jgCategoryModal");
        var form = document.getElementById("jgCategoryForm");
        var errorBox = document.getElementById("jgCategoryFormError");
        var submitBtn = document.getElementById("jgCategorySubmitBtn");
        var titleEl = document.getElementById("jgCategoryModalTitle");
        var idInput = document.getElementById("CategoryId");
        var nameInput = document.getElementById("CategoryName");
        var createBtn = document.getElementById("jgNewCategoryBtn");
        var table = document.getElementById("jgCategoriesTable");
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
                titleEl.textContent = "Nueva categoría";
                idInput.value = "0";
                nameInput.value = "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
            });
        }

        if (form && modalEl) {
            form.addEventListener("submit", function (event) {
                event.preventDefault();
                clearError();

                var name = nameInput.value.trim();
                if (!name || name.length > 80) {
                    showError("El nombre de la categoría es obligatorio y no puede superar 80 caracteres.");
                    nameInput.focus();
                    return;
                }

                submitBtn.disabled = true;

                var payload = {
                    id: parseInt(idInput.value || "0", 10),
                    name: name
                };

                window.JoyGames.http
                    .postJson(form.action, payload)
                    .then(function (data) {
                        var item = data && data.item;
                        var dt = getDataTable();
                        var deleteUrl = (table && table.getAttribute("data-delete-url")) || "";

                        if (item) {
                            if (data.isNew || !activeRow) {
                                var newRow = buildCategoryRow(item, deleteUrl);
                                if (dt) {
                                    dt.row.add(newRow).draw(false);
                                } else if (table && table.tBodies[0]) {
                                    table.tBodies[0].appendChild(newRow);
                                }
                            } else {
                                activeRow.cells[1].textContent = item.name;

                                var editBtn = activeRow.querySelector("[data-jg-edit-category]");
                                var delBtn = activeRow.querySelector("[data-jg-delete-category]");

                                if (editBtn) {
                                    editBtn.setAttribute("data-category-name", item.name);
                                    editBtn.setAttribute("aria-label", "Editar " + item.name);
                                }

                                if (delBtn) {
                                    delBtn.setAttribute("data-category-name", item.name);
                                    delBtn.setAttribute("aria-label", "Eliminar " + item.name);
                                }

                                if (dt) {
                                    dt.row(activeRow).invalidate().draw(false);
                                }
                            }
                        }

                        window.bootstrap.Modal.getOrCreateInstance(modalEl).hide();
                        window.JoyGames.notify.success((data && data.message) || "Categoría guardada.");
                    })
                    .catch(function (error) {
                        showError((error && error.message) || "No se pudo guardar la categoría.");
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
            var editBtn = event.target.closest("[data-jg-edit-category]");
            if (editBtn && modalEl) {
                activeRow = editBtn.closest("tr");
                clearError();
                titleEl.textContent = "Editar categoría";
                idInput.value = editBtn.getAttribute("data-category-id") || "0";
                nameInput.value = editBtn.getAttribute("data-category-name") || "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
                return;
            }

            var deleteBtn = event.target.closest("[data-jg-delete-category]");
            if (!deleteBtn) {
                return;
            }

            var categoryId = parseInt(deleteBtn.getAttribute("data-category-id") || "0", 10);
            var categoryName = deleteBtn.getAttribute("data-category-name") || "esta categoría";
            var deleteUrl = deleteBtn.getAttribute("data-delete-url");

            if (!categoryId || !deleteUrl) {
                return;
            }

            window.JoyGames.confirm({
                title: "Eliminar categoría",
                message: "¿Seguro que deseas eliminar \"" + categoryName + "\"?",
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
                    .postJson(deleteUrl, { id: categoryId })
                    .then(function (data) {
                        window.JoyGames.datatable.removeRow(table, deleteBtn.closest("tr"));
                        window.JoyGames.notify.success((data && data.message) || "Categoría eliminada.");
                    })
                    .catch(function (error) {
                        deleteBtn.disabled = false;
                        window.JoyGames.notify.error((error && error.message) || "No se pudo eliminar la categoría.");
                    });
            });
        });
    }

    document.addEventListener("DOMContentLoaded", initCategoriesPage);
})(window, document);