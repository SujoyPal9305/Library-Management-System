document.documentElement.classList.add('js');

// Intro splash: first open of the session only
(function () {
    var intro = document.getElementById('intro-overlay');
    if (intro) {
        try {
            if (sessionStorage.getItem('lms_intro_seen')) { intro.style.display = 'none'; }
            else { sessionStorage.setItem('lms_intro_seen', '1'); }
        } catch (e) { }
    }
})();

// Scroll progress bar
(function () {
    var bar = document.getElementById('scroll-progress');
    if (!bar) return;
    window.addEventListener('scroll', function () {
        var h = document.documentElement;
        var max = h.scrollHeight - h.clientHeight;
        var pct = max > 0 ? (h.scrollTop / max) * 100 : 0;
        bar.style.width = pct + '%';
    }, { passive: true });
})();

// Reveal on scroll
(function () {
    var els = document.querySelectorAll('.card, .reveal, .table');
    if (!('IntersectionObserver' in window)) {
        els.forEach(function (e) { e.classList.add('in-view'); });
        return;
    }
    var io = new IntersectionObserver(function (entries) {
        entries.forEach(function (en) {
            if (en.isIntersecting) { en.target.classList.add('in-view'); io.unobserve(en.target); }
        });
    }, { threshold: 0.12 });
    els.forEach(function (e) { io.observe(e); });
})();

// Count-up on dashboard stat numbers
(function () {
    var nums = document.querySelectorAll('.stat-card h2');
    function run(el) {
        var target = parseInt(el.textContent.trim(), 10);
        if (isNaN(target)) return;
        var cur = 0;
        var inc = Math.max(1, Math.ceil(target / 30));
        el.textContent = '0';
        (function tick() {
            cur += inc;
            if (cur >= target) { el.textContent = target; return; }
            el.textContent = cur;
            requestAnimationFrame(tick);
        })();
    }
    if (!('IntersectionObserver' in window)) { nums.forEach(run); return; }
    var io = new IntersectionObserver(function (entries) {
        entries.forEach(function (en) {
            if (en.isIntersecting) { run(en.target); io.unobserve(en.target); }
        });
    }, { threshold: 0.5 });
    nums.forEach(function (n) { io.observe(n); });
})();

// Subtle 3D tilt on featured book cards
(function () {
    var cards = document.querySelectorAll('.featured-card');
    cards.forEach(function (card) {
        card.addEventListener('mousemove', function (e) {
            var r = card.getBoundingClientRect();
            var px = (e.clientX - r.left) / r.width - 0.5;
            var py = (e.clientY - r.top) / r.height - 0.5;
            card.style.transform = 'perspective(800px) rotateY(' + (px * 6) + 'deg) rotateX(' + (-py * 6) + 'deg) translateY(-4px)';
        });
        card.addEventListener('mouseleave', function () { card.style.transform = ''; });
    });
})();

// Login: single looping video; taglines below it, synced to video phase
(function () {
    var v = document.getElementById('reading-video');
    var box = document.getElementById('taglines');
    if (!box) return;
    var lines = box.querySelectorAll('.tline');
    if (lines.length === 0) return;
    var cur = 0;
    function show(idx) {
        if (idx === cur) return;
        lines[cur].classList.remove('active');
        cur = idx;
        lines[cur].classList.add('active');
    }
    var videoPlaying = false;
    if (v) {
        v.addEventListener('error', function () {
            var pane = document.querySelector('.login-right');
            if (pane) { pane.classList.add('no-video'); }
        }, true);
        v.addEventListener('timeupdate', function () {
            var d = v.duration;
            if (!d || isNaN(d) || d <= 0) return;
            videoPlaying = true;
            var seg = d / lines.length;
            var phase = Math.floor((v.currentTime % d) / seg);
            if (phase >= lines.length) { phase = lines.length - 1; }
            show(phase);
        });
    }
    // Fallback: rotate on a timer if the video never plays
    var fb = setInterval(function () {
        if (videoPlaying) { clearInterval(fb); return; }
        show((cur + 1) % lines.length);
    }, 3500);
})();