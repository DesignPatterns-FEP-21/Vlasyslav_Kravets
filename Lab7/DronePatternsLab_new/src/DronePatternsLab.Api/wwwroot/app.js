const API = "http://localhost:5000"; // заміни якщо твій API на іншому порту

async function loadPatterns() {
    const box = document.getElementById("patterns");
    box.innerHTML = "Завантаження...";

    const res = await fetch(`${API}/patterns`);
    const data = await res.json();

    box.innerHTML = "";

    data.forEach(p => {
        const div = document.createElement("div");
        div.className = "item";

        div.innerHTML = `
            <div>
                <b>${p.name}</b><br>
                Тип: ${p.type}<br>
                Швидкість: ${p.speed}
            </div>
            <button onclick="deletePattern(${p.id})">Видалити</button>
        `;

        box.appendChild(div);
    });
}

async function createPattern() {
    const payload = {
        name: document.getElementById("name").value,
        type: document.getElementById("type").value,
        speed: Number(document.getElementById("speed").value),
        radius: Number(document.getElementById("radius").value),
        points: Number(document.getElementById("points").value)
    };

    await fetch(`${API}/patterns`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(payload)
    });

    loadPatterns();
}

async function deletePattern(id) {
    await fetch(`${API}/patterns/${id}`, {
        method: "DELETE"
    });

    loadPatterns();
}

loadPatterns();
