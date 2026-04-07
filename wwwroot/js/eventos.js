document.addEventListener("DOMContentLoaded", function () {
    cargarEventos();
    cargarCompras();

    document.getElementById("btnComprar").addEventListener("click", comprarTiquetes);
});

async function cargarEventos() {
    const tabla = document.getElementById("tablaEventos");

    tabla.innerHTML = "";

    try {
        const response = await fetch("/api/eventos", {
            method: "GET",
            credentials: "include"
        });

        if (!response.ok) {
            mostrarMensaje("No se pudieron cargar los eventos.", "danger");
            return;
        }

        const eventos = await response.json();

        if (eventos.length === 0) {
            tabla.innerHTML = `
                <tr>
                    <td colspan="6" class="text-center text-muted py-4">
                        No hay eventos registrados.
                    </td>
                </tr>
            `;
            return;
        }

        eventos.forEach(evento => {
            const fila = `
                <tr>
                    <td class="fw-semibold">${evento.nombre}</td>
                    <td>${new Date(evento.fecha).toLocaleString()}</td>
                    <td>${evento.lugar}</td>
                    <td>₡ ${evento.precio}</td>
                    <td>
                        <span class="badge bg-${evento.cantidadDisponible > 0 ? 'success' : 'danger'}">
                            ${evento.cantidadDisponible}
                        </span>
                    </td>
                    <td class="text-center">
                        <button class="btn btn-primary btn-sm rounded-3" onclick="seleccionarEvento(${evento.id}, '${evento.nombre}')">
                            Comprar
                        </button>
                    </td>
                </tr>
            `;
            tabla.innerHTML += fila;
        });
    } catch (error) {
        mostrarMensaje("Error al cargar eventos.", "danger");
        console.error(error);
    }
}

function seleccionarEvento(id, nombre) {
    document.getElementById("eventoId").value = id;
    mostrarMensaje(`Evento seleccionado: ${nombre}`, "info");
}

async function comprarTiquetes() {
    const eventoId = parseInt(document.getElementById("eventoId").value);
    const nombreCliente = document.getElementById("nombreCliente").value;
    const cantidad = parseInt(document.getElementById("cantidad").value);

    if (!eventoId) {
        mostrarMensaje("Seleccione un evento antes de comprar.", "warning");
        return;
    }

    if (!nombreCliente || !cantidad || cantidad <= 0) {
        mostrarMensaje("Complete correctamente el nombre y la cantidad.", "warning");
        return;
    }

    try {
        const response = await fetch("/api/compras", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                eventoId,
                nombreCliente,
                cantidad
            })
        });

        const data = await response.json();

        if (response.ok) {
            mostrarMensaje("Compra realizada con éxito.", "success");
            document.getElementById("nombreCliente").value = "";
            document.getElementById("cantidad").value = "";
            document.getElementById("eventoId").value = "";

            cargarEventos();
            cargarCompras();
        } else {
            mostrarMensaje(data.message || "No se pudo completar la compra.", "danger");
        }
    } catch (error) {
        mostrarMensaje("Error al realizar la compra.", "danger");
        console.error(error);
    }
}

async function cargarCompras() {
    const tabla = document.getElementById("tablaCompras");
    tabla.innerHTML = "";

    try {
        const response = await fetch("/api/compras", {
            method: "GET",
            credentials: "include"
        });

        if (!response.ok) {
            tabla.innerHTML = `
                <tr>
                    <td colspan="6" class="text-center text-muted py-4">
                        No se pudo cargar el historial.
                    </td>
                </tr>
            `;
            return;
        }

        const compras = await response.json();

        if (compras.length === 0) {
            tabla.innerHTML = `
                <tr>
                    <td colspan="6" class="text-center text-muted py-4">
                        No hay compras registradas.
                    </td>
                </tr>
            `;
            return;
        }

        compras.forEach(compra => {
            const fila = `
                <tr>
                    <td>${compra.id}</td>
                    <td>${compra.eventoId}</td>
                    <td>${compra.nombreCliente}</td>
                    <td>${compra.cantidad}</td>
                    <td>₡ ${compra.total}</td>
                    <td>${new Date(compra.fechaCompra).toLocaleString()}</td>
                </tr>
            `;
            tabla.innerHTML += fila;
        });
    } catch (error) {
        console.error(error);
    }
}

function mostrarMensaje(texto, tipo) {
    const mensaje = document.getElementById("mensaje");
    mensaje.className = `alert alert-${tipo} mb-4`;
    mensaje.textContent = texto;
    mensaje.classList.remove("d-none");
}