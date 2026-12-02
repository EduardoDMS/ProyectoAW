const API_BASE_URL = "https://localhost:7043";

document.addEventListener("DOMContentLoaded", () => {

    document
        .getElementById("formLogin")
        .addEventListener("submit", login);

});

async function login(e) {

    e.preventDefault();

    const username =
        document.getElementById("Username").value;

    const password =
        document.getElementById("Password").value;

    try {

        const response = await fetch(
            `${API_BASE_URL}/api/auth/login`,
            {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    username,
                    password
                })
            });

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(
                resultado.detail ||
                "Usuario o contraseña incorrectos"
            );
        }

        localStorage.setItem(
            "token",
            resultado.token
        );

        localStorage.setItem(
            "usuario",
            JSON.stringify(resultado.usuario)
        );

        if (resultado.usuario.rol === "Administrador" || resultado.usuario.idrol === 1) {
            window.location.href = "/Dashboard";
            return;
        }
       
        window.location.href = "/Home";
    }
    catch (error) {

        const mensajeError =
            document.getElementById("mensajeError");

        mensajeError.innerText = error.message;
        mensajeError.classList.remove("d-none");

        console.error(error);
    }
}