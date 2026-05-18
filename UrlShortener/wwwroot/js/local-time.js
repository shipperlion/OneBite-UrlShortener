document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll("[data-utc]").forEach(element => {
        const utcValue = element.dataset.utc;

        if (!utcValue) {
            return;
        }

        const date = new Date(utcValue);
        element.textContent = date.toLocaleString();
    });
});