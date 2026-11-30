(function (window) {
    "use strict";

    window.JoyGames = window.JoyGames || {};

    function buildHeaders(customHeaders, includeToken) {
        var headers = Object.assign(
            {
                "X-Requested-With": "XMLHttpRequest"
            },
            customHeaders || {}
        );

        if (includeToken && window.JoyGames.antiforgery) {
            var token = window.JoyGames.antiforgery.getToken();
            if (token) {
                headers["RequestVerificationToken"] = token;
            }
        }

        return headers;
    }

    function parseResponse(response) {
        var contentType = response.headers.get("content-type") || "";
        var isJson = contentType.indexOf("application/json") !== -1;

        if (!response.ok) {
            if (isJson) {
                return response.json().then(function (data) {
                    var error = new Error(data.message || "Error en la solicitud.");
                    error.status = response.status;
                    error.payload = data;
                    throw error;
                });
            }

            var genericError = new Error("Error HTTP " + response.status);
            genericError.status = response.status;
            throw genericError;
        }

        if (response.status === 204) {
            return null;
        }

        return isJson ? response.json() : response.text();
    }

    function get(url, options) {
        var config = options || {};
        return fetch(url, {
            method: "GET",
            headers: buildHeaders(config.headers, false),
            signal: config.signal
        }).then(parseResponse);
    }

    function postJson(url, payload, options) {
        var config = options || {};
        var headers = buildHeaders(
            Object.assign({ "Content-Type": "application/json" }, config.headers),
            true
        );

        return fetch(url, {
            method: "POST",
            headers: headers,
            body: JSON.stringify(payload),
            signal: config.signal
        }).then(parseResponse);
    }

    window.JoyGames.http = {
        get: get,
        postJson: postJson
    };
})(window);