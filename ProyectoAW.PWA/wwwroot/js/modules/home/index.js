// VARIABLES GLOBALES

// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    cargarGuias();
});

// CARGA DE DATOS
async function cargarGuias() {
    try {
        const response = await fetch(`${API_BASE_URL}/api/guias`, {
            credentials:"include"
        });

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las guias');
        }

        if (resultado.exito) {
            const guias = resultado.datos;

            console.log(guias);
        }
    } catch (error) {
        console.error('Error: ', error.message)
    }
}

// EVENTOS