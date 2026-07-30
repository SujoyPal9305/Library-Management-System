document.addEventListener("DOMContentLoaded", function () {
    initLoginVideoCarousel();
    initLoginTaglines();
});

function initLoginVideoCarousel() {
    var pane = document.getElementById("loginMediaPane");
    if (!pane) return;

    var videos = Array.prototype.slice.call(pane.querySelectorAll(".login-video"));
    if (videos.length === 0) return;

    var loadedCount = 0;
    var failedCount = 0;
    var current = 0;
    var started = false;

    function resolveSrc(el) { return el.getAttribute("data-src"); }

    function tryStart() {
        if (started) return;
        started = true;
        videos[current].classList.add("active");
        var p = videos[current].play();
        if (p && p.catch) p.catch(function () { advance(); });
    }

    function advance() {
        var next = (current + 1) % videos.length;
        var attempts = 0;
        while (videos[next].dataset.failed === "true" && attempts < videos.length) {
            next = (next + 1) % videos.length;
            attempts++;
        }
        if (attempts >= videos.length) { showFallback(); return; }
        videos[current].classList.remove("active");
        current = next;
        videos[current].classList.add("active");
        var p = videos[current].play();
        if (p && p.catch) p.catch(advance);
    }

    function showFallback() { pane.classList.add("show-fallback"); }

    videos.forEach(function (v) {
        v.src = resolveSrc(v);
        v.addEventListener("loadeddata", function () { loadedCount++; tryStart(); });
        v.addEventListener("ended", advance);
        v.addEventListener("error", function () {
            v.dataset.failed = "true";
            failedCount++;
            if (failedCount === videos.length) showFallback();
            else if (v === videos[current]) advance();
        });
    });

    setTimeout(function () { if (loadedCount === 0) showFallback(); }, 2500);
}

function initLoginTaglines() {
    var lines = Array.prototype.slice.call(document.querySelectorAll(".login-tagline"));
    if (lines.length <= 1) return;

    var current = 0;
    var HOLD_MS = 4200;
    var FADE_MS = 800;

    setInterval(function () {
        var currentEl = lines[current];
        var next = (current + 1) % lines.length;
        var nextEl = lines[next];

        currentEl.classList.remove("active");
        setTimeout(function () { nextEl.classList.add("active"); }, FADE_MS * 0.4);

        current = next;
    }, HOLD_MS);
}