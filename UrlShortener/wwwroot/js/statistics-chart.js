function renderClicksByDayChart(canvasId, data) {
    const canvas = document.getElementById(canvasId);

    if (!canvas || !data || data.length === 0) {
        return;
    }

    new Chart(canvas, {
        type: "line",
        data: {
            labels: data.map(x => x.Label),
            datasets: [{
                label: "Clicks",
                data: data.map(x => x.Count),
                tension: 0.3
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        precision: 0
                    }
                }
            }
        }
    });
}

function renderBarChart(canvasId, data, label) {
    const canvas = document.getElementById(canvasId);

    if (!canvas || !data || data.length === 0) {
        return;
    }

    new Chart(canvas, {
        type: "bar",
        data: {
            labels: data.map(x => x.Label),
            datasets: [{
                label: label,
                data: data.map(x => x.Count)
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        precision: 0
                    }
                }
            }
        }
    });
}