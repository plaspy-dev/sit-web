(function () {
    var url = "https://org-21.example.test/sitbeta/";
    var urljs = "js15/";
    // javascript version
    var version = 2;
    window._alert = window.alert;
    window.alert = function (msg) {
        console.log("alert: " + msg);
    }

    function loadScripts() {
        var s = document.createElement('script');
        s.src = url + "samsung/samsungi.js?v=" + version;
        document.head.appendChild(s);
    }

    if (typeof window.jQuery === "undefined") {
        var $temp = window.$;
        var s = document.createElement('script');
        s.src = url + urljs + "jquery-1.11.1.min.js";
        document.head.appendChild(s);
        s.addEventListener("load", function () {
            window.$ = $temp;
            loadScripts();
        }, false);
    } else loadScripts();
})();