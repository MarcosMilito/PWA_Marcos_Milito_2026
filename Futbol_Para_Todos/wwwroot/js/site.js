function mostrarAlertaTienda(mensaje, tipo) {
    let alerta = document.getElementById("alertaTienda");

    if (alerta == null) return;

    alerta.className = `alert alert-${tipo}`;
    alerta.textContent = mensaje;

    setTimeout(function () {
        alerta.className = "alert d-none";
        alerta.textContent = "";
    }, 2000);
}

function mostrarToastTienda(mensaje) {
    document.getElementById("mensajeToastTienda").textContent = mensaje;

    let toast = new bootstrap.Toast(document.getElementById("toastTienda"));
    toast.show();
}

function agregarAlCarrito(boton) {
    let card = boton.closest(".producto-card");

    let nombre = card.dataset.nombre;
    let precio = parseInt(card.dataset.precio);
    let talle = card.querySelector(".talle").value;

    if (talle === "") {
        mostrarAlertaTienda("Debe seleccionar un talle.", "danger");
        return;
    }

    let tabla = document.getElementById("tablaCarrito");

    tabla.innerHTML += `
        <tr>
            <td>${nombre}</td>
            <td>${talle}</td>
            <td class="precio-carrito">${precio}</td>
            <td>
                <button class="btn btn-danger btn-sm" onclick="eliminarDelCarrito(this)">
                    Eliminar
                </button>
            </td>
        </tr>
    `;

    actualizarTotalCarrito();

    mostrarAlertaTienda("Producto agregado correctamente.", "success");
    mostrarToastTienda("Producto agregado al carrito.");
}

function eliminarDelCarrito(boton) {
    boton.closest("tr").remove();

    actualizarTotalCarrito();

    mostrarAlertaTienda("Producto eliminado del carrito.", "warning");
    mostrarToastTienda("Producto eliminado.");
}

function actualizarTotalCarrito() {
    let precios = document.querySelectorAll(".precio-carrito");
    let total = 0;

    precios.forEach(function (precio) {
        total += parseInt(precio.textContent);
    });

    document.getElementById("totalCarrito").textContent = total;
    document.getElementById("totalModal").textContent = total;
}

function vaciarCarrito() {
    document.getElementById("tablaCarrito").innerHTML = "";
    actualizarTotalCarrito();

    mostrarAlertaTienda("Carrito vacío.", "info");
}

function abrirModalCompra() {
    let filas = document.querySelectorAll("#tablaCarrito tr");

    if (filas.length === 0) {
        mostrarAlertaTienda("El carrito está vacío.", "danger");
        return;
    }

    let modal = new bootstrap.Modal(document.getElementById("modalCompra"));
    modal.show();
}

function confirmarCompra() {
    mostrarAlertaTienda("Compra confirmada correctamente.", "success");
    mostrarToastTienda("Compra confirmada.");

    vaciarCarrito();
}