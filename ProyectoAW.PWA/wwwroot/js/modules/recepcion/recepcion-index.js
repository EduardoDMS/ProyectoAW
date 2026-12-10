// VARIABLES GLOBALES


// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    cargarGuiasRecepcion();
});

// CARGA DE DATOS
async function cargarGuiasRecepcion() {
    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/guias/entrada/pendiente`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las guias');
        }

        if (resultado.exito) {
            const guias = resultado.datos;

            console.log(guias);

            renderizarGuias(guias);
        }
    } catch (error) {
        console.error('Error: ', error.message);
    }
}

// INICIALIZAR DATOS
function crearFila(etiqueta, valor) {
    if (!valor) return '';

    return `
        <div class="col-6">
            <p class="card-subtitle">
                ${etiqueta}:
            </p>
        </div>
        <div class="col-6">
            <p class="card-subtitle text-black fw-normal">
                ${valor}
            </p>
        </div>
    `;
}

function formatearFecha(fecha) {
    if (!fecha) return '-';

    return new Date(fecha).toLocaleString('es-PE', {
        day: 'numeric',
        month: 'short',
        year: 'numeric',
        hour: 'numeric',
        minute: '2-digit',
        hour12: true
    });
}

function renderizarGuias(guias) {
    const contenedor = document.getElementById('contenedorGuias');
    const urlDetalle = contenedor.dataset.urlDetalle;

    contenedor.innerHTML = '';

    guias.forEach(guia => {
        const datosRelacionados = `
            ${crearFila('Proveedor', guia.proveedor)}
            ${crearFila('Cliente', guia.cliente)}
            ${crearFila('Almacén origen', guia.almacenOrigen)}
            ${crearFila('Almacén destino', guia.almacenDestino)}
        `;

        const card = `   
            <div class="col-md-12 d-flex align-items-stretch">
                <a class="w-100" href="${urlDetalle}?id=${guia.idGuia}">
                    <div class="card w-100">
                        <div class="p-3">
                            <!-- Numero de guia -->
                            <h4 class="card-title mb-1">${guia.numeroGuia}</h4>

                            <!-- Fecha programada guia -->
                            <p class="card-subtitle mb-3">${formatearFecha(guia.fechaProgramada)}</p>

                            <!-- Datos resumen guia -->
                            <div class="row" id="contenedorGuias">
                                ${crearFila('Motivo', guia.motivo)}
                                ${datosRelacionados}
                            </div>
                        </div>
                    </div>
                </a>
            </div>
        `;

        contenedor.insertAdjacentHTML('beforeend', card);
    });   
}
