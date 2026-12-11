(function (window, document) {
    "use strict";

    function initCategoriesPage() {
        var modalEl = document.getElementById("jgCategoryModal");
        var titleEl = document.getElementById("jgCategoryModalTitle");
        var idInput = document.getElementById("CategoryId");
        var nameInput = document.getElementById("CategoryName");
        var createBtn = document.getElementById("jgNewCategoryBtn");
        var table = document.getElementById("jgCategoriesTable");

        if (createBtn && modalEl) {
            createBtn.addEventListener("click", function () {
                titleEl.textContent = "Nueva categoría";
                idInput.value = "0";
                nameInput.value = "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
            });
        }

        if (!table) {
            return;
        }

        table.addEventListener("click", function (event) {
            var editBtn = event.target.closest("[data-jg-edit-category]");
            if (editBtn && modalEl) {
                titleEl.textContent = "Editar categoría";
                idInput.value = editBtn.getAttribute("data-category-id") || "0";
                nameInput.value = editBtn.getAttribute("data-category-name") || "";
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
                return;
            }

            var deleteBtn = event.target.closest("[data-jg-delete-category]");
            if (deleteBtn) {
                var categoryId = parseInt(deleteBtn.getAttribute("data-category-id") || "0", 10);
                var categoryName = deleteBtn.getAttribute("data-category-name") || "esta categoría";
                var deleteUrl = deleteBtn.getAttribute("data-delete-url");

                if (!categoryId || !deleteUrl) {
                    return;
                }

                if (!window.confirm("¿Eliminar la categoría \"" + categoryName + "\"?")) {
                    return;
                }

                deleteBtn.disabled = true;

                window.JoyGames.http
                    .postJson(deleteUrl, { id: categoryId })
                    .then(function (data) {
                        var row = deleteBtn.closest("tr");
                        if (row) {
                            row.remove();
                        }
                        window.JoyGames.notify.success((data && data.message) || "Categoría eliminada.");
                    })
                    .catch(function (error) {
                        deleteBtn.disabled = false;
                        window.JoyGames.notify.error(error.message || "No se pudo eliminar la categoría.");
                    });
            }
        });
    }

    document.addEventListener("DOMContentLoaded", initCategoriesPage);
})(window, document);