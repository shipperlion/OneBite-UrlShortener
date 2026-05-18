async function copyToClipboard(url, element) {
    await navigator.clipboard.writeText(url);

    const wrapper = element.closest(".share-wrapper") ?? element;
    showTooltip(wrapper, "Copied!");
}

function showTooltip(element, text) {
    const oldTooltip = element.querySelector(".copy-tooltip");
    if (oldTooltip) oldTooltip.remove();

    const tooltip = document.createElement("span");
    tooltip.className = "copy-tooltip";
    tooltip.textContent = text;

    element.appendChild(tooltip);

    setTimeout(() => {
        tooltip.remove();
    }, 1200);
}

function toggleShareMenu(button) {
    const wrapper = button.closest(".share-wrapper");
    const menu = wrapper.querySelector(".share-menu");

    document.querySelectorAll(".share-menu.show").forEach(x => {
        if (x !== menu) x.classList.remove("show");
    });

    menu.classList.toggle("show");
}

document.addEventListener("click", function (event) {
    if (!event.target.closest(".share-wrapper")) {
        document.querySelectorAll(".share-menu.show")
            .forEach(x => x.classList.remove("show"));
    }
});

function toggleProfileMenu() {
    const menu = document.getElementById("profileSidebar");
    menu.classList.toggle("open");
}