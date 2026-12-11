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

      if (!window.confirm("¿Eliminar \"" + gameTitle + "\" del catálogo?")) {
        return;
      }

      button.disabled = true;

      window.JoyGames.http
        .postJson(deleteUrl, { id: gameId })
        .then(function (data) {
          var row = button.closest("tr");
          if (row) {
            row.remove();
          }
          window.JoyGames.notify.success((data && data.message) || "Videojuego eliminado.");
        })
        .catch(function (error) {
          button.disabled = false;
          window.JoyGames.notify.error(error.message || "No se pudo eliminar el videojuego.");
        });
    });
  }

  document.addEventListener("DOMContentLoaded", bindDeleteButtons);
})(window, document);