document.getElementById("btnRegister").addEventListener("click", async function () {
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;
    const confirmPassword = document.getElementById("confirmPassword").value;

    if (!email || !password || !confirmPassword) {
        mostrarMensaje("Complete todos los campos.", "warning");
        return;
    }

    try {
        const response = await fetch("/api/auth/register", {
            method: "POST",
            headers: {
                "Content-Type": "application/json"
            },
            credentials: "include",
            body: JSON.stringify({
                email,
                password,
                confirmPassword
            })
        });

        const data = await response.json();

        if (response.ok) {
            mostrarMensaje(data.message || "Registro exitoso.", "success");
            setTimeout(() => {
                window.location.href = "/Home/Login";
            }, 1200);
        } else {
            mostrarMensaje(data.message || "Error en el registro.", "danger");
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