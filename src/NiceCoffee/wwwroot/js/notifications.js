// Real-time SignalR Order Notifications Client
(function () {
    const isAuthenticated = document.body.dataset.authenticated === "true";
    if (!isAuthenticated || typeof signalR === "undefined") return;

    const toastContainer = document.getElementById("signalrToastContainer");
    if (!toastContainer) return;

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/orders")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveOrderNotification", function (message) {
        const toastEl = document.createElement("div");
        toastEl.className = "toast align-items-center text-bg-dark border border-warning shadow-lg show";
        toastEl.setAttribute("role", "alert");
        toastEl.innerHTML = `
            <div class="d-flex">
                <div class="toast-body fw-bold">
                    <i class="fas fa-bell text-warning me-2"></i> ${escapeHtml(message)}
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="إغلاق"></button>
            </div>
        `;
        toastContainer.appendChild(toastEl);

        if (typeof twemoji !== "undefined") {
            twemoji.parse(toastEl, { folder: "svg", ext: ".svg" });
        }

        setTimeout(function () {
            toastEl.remove();
        }, 8000);
    });

    connection.start().catch(function (err) {
        console.warn("SignalR connection failed:", err.toString());
    });

    function escapeHtml(str) {
        const div = document.createElement("div");
        div.textContent = str;
        return div.innerHTML;
    }
})();
