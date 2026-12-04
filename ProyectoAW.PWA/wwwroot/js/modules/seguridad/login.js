document.addEventListener("DOMContentLoaded", () => {
    document.getElementById("formLogin").addEventListener("submit", login);
});

async function login(e) {
    e.preventDefault();

    const username = document.getElementById("Username").value.trim();
    const password = document.getElementById("Password").value;
    const mensajeError = document.getElementById("mensajeError");
    const btnIngresar = document.getElementById("btnIngresar");

    mensajeError.classList.add("d-none");
    btnIngresar.disabled = true;
    btnIngresar.innerText = "Ingresando...";

    try {
        const response = await fetch("/api/auth/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username, password })
        });

        const resultado = await response.json().catch(() => ({}));

        if (!response.ok) {
            throw new Error(
                resultado.detail || resultado.mensaje || resultado.message ||
                "Usuario o contraseña incorrectos");
        }

        localStorage.setItem("token", resultado.token);
        if (resultado.usuario) {
            localStorage.setItem("usuario", JSON.stringify(resultado.usuario));
        }

        window.location.href = "/";
    } catch (error) {
        mensajeError.innerText = error.message;
        mensajeError.classList.remove("d-none");
        btnIngresar.disabled = false;
        btnIngresar.innerText = "Ingresar";
    }
}

async function cerrarSesion() {
    await fetch("/api/auth/logout", { method: "POST" });
    localStorage.clear();
    window.location.href = "/Auth/Login";
}
