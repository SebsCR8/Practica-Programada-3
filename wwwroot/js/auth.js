document.getElementById("btnLogin").addEventListener("click", async function () {
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    if (!email || !password) {
        mostrarMensaje("Debe completar el correo y la contraseña.", "warning");
        return;
    }

    try {
        const response = await fetch("/api/auth/login", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                email: email,
                password: password
            })
        });

        const data = await response.json();

        if (response.ok) {
            mostrarMensaje(data.message || "Login exitoso.", "success");
            setTimeout(() => {
                window.location.href = "/Home/Eventos";
            }, 800);
        } else {
            mostrarMensaje(data.message || "Error en el login.", "danger");
        }
    } catch (error) {
        mostrarMensaje("Error al conectar con el servidor.", "danger");
        console.error(error);
    }
});

function mostrarMensaje(texto, tipo) {
    const mensaje = document.getElementById("mensaje");
    mensaje.className = `alert alert-${tipo}`;
    mensaje.textContent = texto;
    mensaje.classList.remove("d-none");
}