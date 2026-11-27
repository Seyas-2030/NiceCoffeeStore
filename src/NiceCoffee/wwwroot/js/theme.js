// Theme Toggle, Canvas Particles & Modern Twemoji Renderer
(function () {
    const toggleBtn = document.getElementById("themeToggle");
    const themeIcon = document.getElementById("themeIcon");
    const themeLabel = document.getElementById("themeLabel");
    const themeMeta = document.querySelector('meta[name="theme-color"]');
    const body = document.body;

    function applyTheme(theme) {
        const isDark = theme === "dark-mode";
        body.classList.remove("dark-mode", "light-mode");
        body.classList.add(theme);
        if (themeIcon) {
            themeIcon.className = isDark ? "fas fa-sun" : "fas fa-moon";
        }
        if (themeLabel) {
            themeLabel.textContent = isDark ? "فاتح" : "داكن";
        }
        if (themeMeta) {
            themeMeta.setAttribute("content", isDark ? "#0f0d13" : "#faf6f0");
        }
    }

    const savedTheme = localStorage.getItem("theme") || "dark-mode";
    applyTheme(savedTheme);

    if (toggleBtn) {
        toggleBtn.addEventListener("click", function () {
            const nextTheme = body.classList.contains("dark-mode") ? "light-mode" : "dark-mode";
            applyTheme(nextTheme);
            localStorage.setItem("theme", nextTheme);
        });
    }

    // Canvas Floating Coffee-Steam Particles
    const canvas = document.getElementById("backgroundCanvas");
    const prefersReducedMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    if (canvas && canvas.getContext && !prefersReducedMotion) {
        const ctx = canvas.getContext("2d");
        const bubbles = [];

        function resizeCanvas() {
            canvas.width = window.innerWidth;
            canvas.height = window.innerHeight;
        }

        window.addEventListener("resize", resizeCanvas);
        resizeCanvas();

        const count = window.innerWidth < 768 ? 28 : 50;
        for (let i = 0; i < count; i++) {
            bubbles.push({
                x: Math.random() * canvas.width,
                y: Math.random() * canvas.height,
                radius: Math.random() * 5 + 2,
                speed: Math.random() * 0.6 + 0.25,
                angle: Math.random() * Math.PI * 2
            });
        }

        function animateBubbles() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            const isDark = body.classList.contains("dark-mode");
            ctx.fillStyle = isDark ? "rgba(224, 159, 62, 0.12)" : "rgba(184, 107, 27, 0.08)";

            for (const b of bubbles) {
                b.y -= b.speed;
                b.x += Math.sin(b.angle) * 0.35;
                if (b.y + b.radius < 0) {
                    b.y = canvas.height + b.radius;
                    b.x = Math.random() * canvas.width;
                }
                ctx.beginPath();
                ctx.arc(b.x, b.y, b.radius, 0, Math.PI * 2);
                ctx.fill();
            }
            requestAnimationFrame(animateBubbles);
        }

        animateBubbles();
    }

    // Initialize AOS
    if (typeof AOS !== "undefined") {
        AOS.init({ duration: 550, once: true, disable: prefersReducedMotion });
    }

    // Render Modern Vector Emojis (Twemoji SVG) across all OS/Devices
    if (typeof twemoji !== "undefined") {
        twemoji.parse(document.body, {
            folder: "svg",
            ext: ".svg"
        });
    }
})();
