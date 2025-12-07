const apiBase = "http://localhost:5106/api";

async function loadFlights() {
    const res = await fetch(`${apiBase}/flights`);
    const flights = await res.json();

    const tbody = document.querySelector("#flightsTable tbody");
    tbody.innerHTML = "";
    flights.forEach(f => {
        const row = `
            <tr>
                <td>${f.id}</td>
                <td>${f.from}</td>
                <td>${f.to}</td>
                <td>${new Date(f.departureTime).toLocaleString()}</td>
                <td>${f.availableSeats}</td>
                <td><button onclick="deleteFlight(${f.id})">Delete</button></td>
            </tr>`;
        tbody.innerHTML += row;
    });
}

async function addFlight() {
    const flight = {
        from: document.getElementById("from").value,
        to: document.getElementById("to").value,
        departureTime: document.getElementById("time").value,
        availableSeats: parseInt(document.getElementById("seats").value)
    };

    await fetch(`${apiBase}/flights`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(flight)
    });

    loadFlights();
}

async function deleteFlight(id) {
    await fetch(`${apiBase}/flights/${id}`, { method: "DELETE" });
    loadFlights();
}


async function loadBookings() {
    const res = await fetch(`${apiBase}/bookings`);
    const bookings = await res.json();

    const tbody = document.querySelector("#bookingsTable tbody");
    tbody.innerHTML = "";
    bookings.forEach(b => {
        const row = `
            <tr>
                <td>${b.id}</td>
                <td>${b.flightId}</td>
                <td>${b.passengerName}</td>
                <td><button onclick="deleteBooking(${b.id})">Delete</button></td>
            </tr>`;
        tbody.innerHTML += row;
    });
}

async function addBooking() {
    const flightId = document.getElementById("flightId").value;
    const passengerName = document.getElementById("passengerName").value;

    const res = await fetch(`${apiBase}/bookings?flightId=${flightId}&passengerName=${passengerName}`, {
        method: "POST"
    });

    if (res.ok) {
        alert("Booking successful!");
    } else {
        alert("Booking failed. Check flight ID or seats.");
    }

    loadBookings();
}

async function deleteBooking(id) {
    await fetch(`${apiBase}/bookings/${id}`, { method: "DELETE" });
    loadBookings();
}
