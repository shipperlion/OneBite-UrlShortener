document.addEventListener("DOMContentLoaded", function () {
    const dataElement = document.getElementById("statistics-data");

    if (!dataElement) {
        return;
    }

    const data = JSON.parse(dataElement.textContent);

    renderClicksByDayChart("clicksByDayChart", data.clicksByDay);
    renderBarChart("browsersChart", data.browsers, "Clicks");
    renderBarChart("devicesChart", data.devices, "Clicks");
});