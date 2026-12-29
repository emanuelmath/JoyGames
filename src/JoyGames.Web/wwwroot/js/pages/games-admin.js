(function (window, document) {
    "use strict";

    function bindDeleteButtons() {
        var table = document.getElementById("jgGamesAdminTable");
        if (!table) {
            return;
        }

        table.addEventListener("click", function (event) {
            var button = event.target.closest("[data-jg-delete-game]");
            if (!button) {
                return;
            }

            var gameId = button.getAttribute("data-game-id");
            var gameTitle = button.getAttribute("data-game-title") || "este videojuego";
            var deleteUrl = button.getAttribute("data-delete-url");

            if (!gameId || !deleteUrl) {
                return;
            }

            window.JoyGames.confirm({
                title: "Eliminar videojuego",
                message: "¿Seguro que deseas eliminar \"" + gameTitle + "\" del catálogo?",
                detail: "Esta acción no se puede deshacer.",
                confirmText: "Sí, eliminar",
                cancelText: "Cancelar",
                tone: "danger"
            }).then(function (confirmed) {
                if (!confirmed) {
                    return;
                }

                button.disabled = true;

                window.JoyGames.http
                    .postJson(deleteUrl, { id: gameId })
                    .then(function (data) {
                        window.JoyGames.datatable.removeRow(table, button.closest("tr"));
                        window.JoyGames.notify.success((data && data.message) || "Videojuego eliminado.");
                    })
                    .catch(function (error) {
                        button.disabled = false;
                        window.JoyGames.notify.error((error && error.message) || "No se pudo eliminar el videojuego.");
                    });
            });
        });
    }

    document.addEventListener("DOMContentLoaded", bindDeleteButtons);
})(window, document);