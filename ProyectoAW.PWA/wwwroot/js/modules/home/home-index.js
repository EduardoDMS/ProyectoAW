// VARIABLES GLOBALES

// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    cargarResumenGuias();
});

// CARGA DE DATOS
async function cargarResumenGuias() {
    try {
        const response = await fetch(`${API_BASE_URL}/api/guias/resumen`, {
            credentials: "include"
        });

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las guias');
        }

        if (resultado.exito) {
            const resumenGuias = resultado.datos;

            console.log(resumenGuias);
        }

    } catch (error) {
        console.error('Error: ', error.message);
    }
}

// INICIALIZAR DATOS

// EVENTOS