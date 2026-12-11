(function (window, document) {
    "use strict";

    function initReactiveCatalog() {
        var form = document.getElementById("jgCatalogFilterForm");
        var resultsContainer = document.getElementById("jgCatalogResults");
        var searchInput = document.getElementById("SearchTerm");
        var clearBtn = document.getElementById("jgClearFiltersBtn");

        if (!form || !resultsContainer) {
            return;
        }

        var activeController = null;
        var debounceTimer = null;

        function toggleClearButton(params) {
            if (!clearBtn) {
                return;
            }

            var hasFilters =
                Boolean((params.get("SearchTerm") || "").trim()) ||
                Boolean(params.get("CategoryId")) ||
                Boolean(params.get("CompanyId"));

            clearBtn.classList.toggle("d-none", !hasFilters);
        }

        function fetchResults() {
            if (activeController) {
                activeController.abort();
            }

            activeController = new window.AbortController();
            var formData = new window.FormData(form);
            var params = new window.URLSearchParams(formData);
            var queryString = params.toString();
            var requestUrl = form.action + (queryString ? "?" + queryString : "");

            toggleClearButton(params);
            resultsContainer.setAttribute("aria-busy", "true");

            window.fetch(requestUrl, {
                method: "GET",
                headers: {
                    "X-Requested-With": "XMLHttpRequest"
                },
                signal: activeController.signal
            })
                .then(function (response) {
                    if (!response.ok) {
                        throw new Error("No se pudo actualizar el catálogo.");
                    }
                    return response.text();
                })
                .then(function (html) {
                    resultsContainer.innerHTML = html;
                    window.history.replaceState(null, "", requestUrl);
                })
                .catch(function (error) {
                    if (error.name !== "AbortError" && window.JoyGames && window.JoyGames.notify) {
                        window.JoyGames.notify.error(error.message || "Error al filtrar el catálogo.");
                    }
                })
                .finally(function () {
                    resultsContainer.removeAttribute("aria-busy");
                });
        }

        form.addEventListener("submit", function (event) {
            event.preventDefault();
            window.clearTimeout(debounceTimer);
            fetchResults();
        });

        var autoSubmitControls = form.querySelectorAll("[data-jg-autosubmit]");
        autoSubmitControls.forEach(function (control) {
            control.addEventListener("change", function () {
                window.clearTimeout(debounceTimer);
                fetchResults();
            });
        });

        if (searchInput) {
            searchInput.addEventListener("input", function () {
                window.clearTimeout(debounceTimer);
                debounceTimer = window.setTimeout(fetchResults, 300);
            });
        }
    }

    document.addEventListener("DOMContentLoaded", initReactiveCatalog);
})(window, document);