function renderClicksByDayChart(canvasId, data) {
    const canvas = document.getElementById(canvasId);

    if (!canvas || !data || data.length === 0) {
        return;
    }

    new Chart(canvas, {
        type: "line",
        data: {
            labels: data.map(x => x.date),
            datasets: [{
                label: "Clicks",
                data: data.map(x => x.count),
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