// VARIABLES GLOBALES


// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    cargarGuiasEnProceso();
    cargarGuiasAtendidas();

    inicializarEventos();
});


// CARGA DE DATOS
async function cargarGuiasEnProceso() {
    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/guias/Guias-operador/EnProceso`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las guias');
        }

        if (resultado.exito) {
            const guiasEnProceso = resultado.datos;

            console.log(resultado.mensaje);
            console.log(guiasEnProceso);

            renderizarGuias(guiasEnProceso,"contenedorGuiasProceso");
        }
    } catch (error) {
        console.error('Error: ', error.message);
    }
}

async function cargarGuiasAtendidas() {
    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/guias/Guias-operador/Finalizadas`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las guias');
        }

        if (resultado.exito) {
            const guiasAtendidas = resultado.datos;

            console.log(resultado.mensaje);
            console.log(guiasAtendidas);

            renderizarGuias(guiasAtendidas, "contenedorGuiasAtendidas");
        }
    } catch (error) {
        console.error('Error: ', error.message);
    }
}

// INICIALIZAR DATOS
function renderizarGuias(guias, contenedorGuias) {
    const contenedor = document.getElementById(contenedorGuias);
    const urlRecepcion = contenedor.dataset.urlRecepcion;
    const urlDespacho = contenedor.dataset.urlDespacho;

    contenedor.innerHTML = '';

    guias.forEach(guia => {
        const urlDetalle = guia.tipoOperacion === 'Entrada' ? urlRecepcion : urlDespacho;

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

// EVENTOS
function inicializarEventos() {
    alternarEntreGuias();
}
function alternarEntreGuias() {
    const botones = document.querySelectorAll('.btn-group [data-tipo]');

    const contenedorProceso = document.getElementById('contenedorGuiasProceso');
    const contenedorAtendidas = document.getElementById('contenedorGuiasAtendidas');

    botones.forEach(btn => {
        btn.addEventListener('click', () => {
            // Cambiar botona activo
            botones.forEach(b => b.classList.remove('active'));
            btn.classList.add('active');

            // Alternar contenedores
            const tipo = btn.dataset.tipo;

            contenedorProceso.classList.toggle('d-none', tipo !== 'proceso');
            contenedorAtendidas.classList.toggle('d-none', tipo !== 'atendidas');
        });
    });
}