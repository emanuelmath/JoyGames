(function (window, document) {
    "use strict";

    window.JoyGames = window.JoyGames || {};

    var instances = new WeakMap();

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

    function resolveElement(selector) {
        return typeof selector === "string"
            ? document.querySelector(selector)
            : selector;
    }

    function init(selector, customOptions) {
        if (!window.DataTable) {
            return null;
        }

        var element = resolveElement(selector);
        if (!element) {
            return null;
        }

        if (instances.has(element)) {
            return instances.get(element);
        }

        var defaultOptions = {
            language: spanishLanguage,
            pageLength: 10,
            lengthMenu: [5, 10, 25, 50],
            responsive: true,
            order: []
        };

        var mergedOptions = Object.assign({}, defaultOptions, customOptions || {});
        var instance = new window.DataTable(element, mergedOptions);
        instances.set(element, instance);
        return instance;
    }

    function getInstance(selector) {
        var element = resolveElement(selector);
        return element && instances.has(element) ? instances.get(element) : null;
    }

    function removeRow(selector, row) {
        if (!row) {
            return;
        }

        var reducedMotion =
            window.matchMedia &&
            window.matchMedia("(prefers-reduced-motion: reduce)").matches;

        row.classList.add("jg-row-removing");

        window.setTimeout(function () {
            var instance = getInstance(selector);
            if (instance) {
                instance.row(row).remove().draw(false);
                return;
            }

            row.remove();
        }, reducedMotion ? 0 : 190);
    }

    function initAll() {
        var tables = document.querySelectorAll("[data-jg-datatable]");
        tables.forEach(function (table) {
            init(table);
        });
    }

    document.addEventListener("DOMContentLoaded", initAll);

    window.JoyGames.datatable = {
        init: init,
        getInstance: getInstance,
        removeRow: removeRow
    };
})(window, document);