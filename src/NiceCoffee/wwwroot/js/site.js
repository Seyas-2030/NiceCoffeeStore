// NiceCoffee client-side helpers
document.addEventListener("DOMContentLoaded", function () {
    // Auto-dismiss alerts after 5 seconds
    document.querySelectorAll(".alert-dismissible").forEach(function (alertEl) {
        setTimeout(function () {
            if (typeof bootstrap !== "undefined" && bootstrap.Alert) {
                const alert = bootstrap.Alert.getOrCreateInstance(alertEl);
                alert.close();
            }
        }, 5000);
    });
});
