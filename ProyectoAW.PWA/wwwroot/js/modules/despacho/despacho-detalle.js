// VARIABLES GLOBALES

// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    const params = new URLSearchParams(window.location.search);
    const idGuia = params.get('id');

    if (!idGuia || !/^\d+$/.test(idGuia)) {
        console.error("Identificador de guía inválido");
    }

    cargarGuiaDetalle(idGuia);
    inicializarEventos();
});

// CARGA DE DATOS
async function cargarGuiaDetalle(idGuia) {
    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/guias/${idGuia}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las guias');
        }

        if (resultado.exito) {
            const guia = resultado.datos;

            console.log(guia);

            renderizarDetalleGuia(guia);
            actualizarBotonRegistro(guia);
        }

    } catch (error) {
        console.error('Error: ', error.mensaje);
    }
}

// INICIALIZAR DATOS
function renderizarDetalleGuia(guia) {
    document.getElementById('txtNumeroGuia').textContent = guia.numeroGuia ?? '-';

    document.getElementById('txtOperacion').textContent = guia.tipoOperacion ?? '-';
    document.getElementById('txtMotivo').textContent = guia.motivo ?? '-';
    document.getElementById('txtEstado').textContent = guia.estado ?? '-';

    document.getElementById('txtFechaProgramada').textContent = formatearFecha(guia.fechaProgramada);

    const documento = [
        guia.tipoDocumentoReferencia,
        guia.numeroDocumentoReferencia
    ].filter(valor => valor?.trim()).join(' / ');
    document.getElementById('txtDocumentoReferencia').textContent = documento;

    mostrarCampo('divProveedor', 'txtProveedor', guia.proveedor);
    mostrarCampo('divAlmacenDestino', 'txtAlmacenDestino', guia.almacenDestino);
    mostrarCampo('divCliente', 'txtCliente', guia.cliente);
    mostrarCampo('divAlmacenOrigen', 'txtAlmacenOrigen', guia.almacenOrigen);

    renderizarProductos(guia.detalles);
}

function renderizarProductos(detalles) {
    const tbody = document.getElementById('tbodyProductos');

    tbody.innerHTML = '';

    if (!detalles || detalles.length === 0) {
        tbody.innerHTML = `
            
            <tr>              
                <td colspan="2" class="text-center text-muted">
                    No hay productos registrados
                </td>
            </tr>
        `;
        return;
    }

    detalles.forEach(detalle => {
        const fila = document.createElement('tr');

        const tdProducto = document.createElement('td');
        const tdCantidad = document.createElement('td');

        const pProducto = document.createElement('p');
        pProducto.className = 'mb-0 fw-normal fs-4';

        const pCantidad = document.createElement('p');
        pCantidad.className = 'mb-0 fw-normal fs-4 text-center';

        pProducto.textContent = `${detalle.codProducto} / ${detalle.producto}`;
        pCantidad.textContent = detalle.cantidad;

        tdProducto.appendChild(pProducto);
        tdCantidad.appendChild(pCantidad);

        fila.appendChild(tdProducto);
        fila.appendChild(tdCantidad);

        tbody.appendChild(fila);
    });
}

function mostrarCampo(idContenedor, idTexto, valor) {
    const contenedor = document.getElementById(idContenedor);
    const elemento = document.getElementById(idTexto);

    if (valor != null && valor != undefined && String(valor).trim() !== '') {
        elemento.textContent = valor;
        contenedor.classList.remove('d-none');
    } else {
        elemento.textContent = '';
        contenedor.classList.add('d-none');
    }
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

function actualizarBotonRegistro(guia) {
    const btnRegistro = document.getElementById('btnComenzarDespacho');

    if (!btnRegistro) return;

    btnRegistro.removeEventListener('click', tomarGuia);
    btnRegistro.removeEventListener('click', continuarGuia);

    switch (guia.estado) {
        case 'Pendiente':
            btnRegistro.textContent = 'Comenzar despacho';
            btnRegistro.disabled = false;
            btnRegistro.addEventListener('click', tomarGuia);
            break;

        case 'En proceso':
            btnRegistro.textContent = 'Continuar despacho';
            btnRegistro.disabled = false;
            btnRegistro.addEventListener('click', continuarGuia);
            break;

        default:
            btnRegistro.textContent = 'Despacho finalizado';
            btnRegistro.disabled = true;
            break;
    }
}

// EVENTOS
function inicializarEventos() {
    document.getElementById('btnComenzarDespacho').addEventListener('click', tomarGuia);
}

async function tomarGuia() {
    const boton = document.getElementById('btnComenzarDespacho');

    const idGuia = boton.dataset.idGuia;
    const urlOperacion = boton.dataset.urlOperacion;

    try {
        boton.disabled = true;
        const token = localStorage.getItem('token');

        const response = await fetch(
            `${API_BASE_URL}/api/guias/${idGuia}/tomar`,
            {
                method: 'POST',
                headers: {
                    'Authorization': `Bearer ${token}`
                },
                credentials: 'include'
            }
        );

        const resultado = await response.json();
        console.log(resultado.mensaje);

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'No se pudo tomar la guía');
        }

        console.log("INICIAR DESPACHO");
        window.location.href = urlOperacion;

    } catch (error) {
        console.error('Error:', error.message);
        alert(error.message);

    } finally {
        boton.disabled = false;
    }
}

async function continuarGuia() {
    const boton = document.getElementById('btnComenzarDespacho');

    const urlOperacion = boton.dataset.urlOperacion;

    console.log("CONTINUAR DESPACHO");
    window.location.href = urlOperacion;
}