(function (window, document) {
  "use strict";

  window.JoyGames = window.JoyGames || {};

  var spanishLanguage = {
    processing: "Procesando...",
    search: "Buscar:",
    lengthMenu: "Mostrar _MENU_ registros",
    info: "Mostrando _START_ a _END_ de _TOTAL_ registros",
    infoEmpty: "Mostrando 0 a 0 de 0 registros",
    infoFiltered: "(filtrado de _MAX_ registros totales)",
    loadingRecords: "Cargando...",
    zeroRecords: "No se encontraron registros coincidentes",
    emptyTable: "No hay datos disponibles en esta tabla",
    paginate: {
      first: "Primero",
      previous: "Anterior",
      next: "Siguiente",
      last: "Último"
    },
    aria: {
      sortAscending: ": activar para ordenar la columna ascendentemente",
      sortDescending: ": activar para ordenar la columna descendentemente"
    }
  };

  function init(selector, customOptions) {
    if (!window.DataTable) {
      return null;
    }

    var element = typeof selector === "string"
      ? document.querySelector(selector)
      : selector;

    if (!element) {
      return null;
    }

    var defaultOptions = {
      language: spanishLanguage,
      pageLength: 10,
      lengthMenu: [5, 10, 25, 50],
      responsive: true,
      order: []
    };

    var mergedOptions = Object.assign({}, defaultOptions, customOptions || {});
    return new window.DataTable(element, mergedOptions);
  }

  function initAll() {
    var tables = document.querySelectorAll("[data-jg-datatable]");
    tables.forEach(function (table) {
      init(table);
    });
  }

  document.addEventListener("DOMContentLoaded", initAll);

  window.JoyGames.datatable = {
    init: init
  };
})(window, document);