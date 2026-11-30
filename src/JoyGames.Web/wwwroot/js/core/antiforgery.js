(function (window, document) {
  "use strict";

  window.JoyGames = window.JoyGames || {};

  function getToken() {
    var meta = document.querySelector('meta[name="request-verification-token"]');
    if (meta && meta.content) {
      return meta.content;
    }

    var input = document.querySelector('input[name="__RequestVerificationToken"]');
    return input ? input.value : "";
  }

  window.JoyGames.antiforgery = {
    getToken: getToken
  };
})(window, document);