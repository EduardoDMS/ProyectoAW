// VARIABLES GLOBALES

// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    cargarResumenGuias();
});

// CARGA DE DATOS
async function cargarResumenGuias() {
    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/guias/resumen`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();
        console.log(resultado.mensaje);

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las guias');
        }

        if (resultado.exito) {
            const resumenGuias = resultado.datos;

            console.log(resumenGuias);
            

            renderizarResumenGuias(resumenGuias);
        }

    } catch (error) {
        console.error('Error: ', error.message);
    }
}

// INICIALIZAR DATOS
function renderizarResumenGuias(resumenGuias) {
    document.getElementById('txtPendientesEntrada').textContent = resumenGuias.totalEntradas ?? '-';
    document.getElementById('txtPendientesSalida').textContent = resumenGuias.totalSalidas ?? '-';
    document.getElementById('txtGuiasProceso').textContent = resumenGuias.enProceso ?? '-';
}
// EVENTOS