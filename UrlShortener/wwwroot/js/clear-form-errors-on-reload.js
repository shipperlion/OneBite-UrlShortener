window.addEventListener("pageshow", function () {
    const navigation = performance.getEntriesByType("navigation")[0];

    if (navigation && navigation.type === "reload") {
        window.location.replace("/");
    }
});