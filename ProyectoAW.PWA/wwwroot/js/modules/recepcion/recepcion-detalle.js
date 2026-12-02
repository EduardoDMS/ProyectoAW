// VARIABLES GLOBALES


// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    const params = new URLSearchParams(window.location.search);
    const idGuia = params.get('id');

    if (!idGuia || !/^\d+$/.test(idGuia)) {
        console.error("Identificador de guía inválido");
    }

    console.log(idGuia);
});

// CARGA DE DATOS


// INICIALIZAR DATOS


// EVENTOS