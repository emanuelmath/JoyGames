(function (document) {
    "use strict";

    function highlightActiveNavigation() {
        var currentPath = window.location.pathname.toLowerCase();
        var links = document.querySelectorAll(".jg-nav-link");

        links.forEach(function (link) {
            var href = link.getAttribute("href");
            if (!href) {
                return;
            }

            var normalizedHref = href.toLowerCase();
            var isRootMatch = normalizedHref === "/" && currentPath === "/";
            var isSectionMatch = normalizedHref !== "/" && currentPath.indexOf(normalizedHref) === 0;

            if (isRootMatch || isSectionMatch) {
                link.classList.add("is-active");
                link.setAttribute("aria-current", "page");
            }
        });
    }

    function bindCoverFallbacks() {
        var covers = document.querySelectorAll(".jg-game-cover");

        covers.forEach(function (img) {
            img.addEventListener("error", function () {
                var wrapper = img.closest(".jg-game-cover-wrapper");
                if (wrapper) {
                    wrapper.classList.add("is-broken");
                }
            });

            if (img.complete && img.naturalWidth === 0) {
                var wrapper = img.closest(".jg-game-cover-wrapper");
                if (wrapper) {
                    wrapper.classList.add("is-broken");
                }
            }
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        highlightActiveNavigation();
        bindCoverFallbacks();
    });
})(document);