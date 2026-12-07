// VARIABLES GLOBALES
const botonesPasos = document.querySelectorAll('.step-btn');
const contenidosPasos = document.querySelectorAll('.step-content');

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

            document.getElementById('txtIdGuia').value = guia.idGuia;
            document.getElementById('txtNumeroGuia').textContent = guia.numeroGuia;

            renderizarGuia(guia);

            renderizarCardsProductoRegistro(guia.detalles);

        }

    } catch (error) {
        console.error('Error: ', error.message);
    }
}

// INICIALIZAR DATOS
function renderizarGuia(guia) {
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

function renderizarCardsProductoRegistro(detalles) {
    const contenedor = document.getElementById('contenedorProductosGuia');
    contenedor.innerHTML = '';

    if (!detalles || detalles.length == 0) {
        contenedor.innerHTML = `
            <div class="col-12 text-center py-4">
                <p class="text-muted mb-0">
                    No hay productos registrados en esta guía
                </p>
            </div>
        `;
        return;
    }

    detalles.forEach(detalle => {
        const cantidadSolicitada = Number(detalle.cantidad);
        const cantidadRegistrada = 0;

        const porcentaje = cantidadSolicitada > 0 ? (cantidadRegistrada / cantidadSolicitada) * 100 : 0;

        const card = `
            
            <div class="col-12 d-flex align-items-stretch">
                <div class="card w-100 mb-3">
                    <div class="p-3">

                        <!-- Producto -->
                        <div class="d-flex justify-content-between">
                            <h4 class="card-title mb-1">
                                ${detalle.codProducto} / ${detalle.producto}
                            </h4>
                            <button class="btn btn-sm btn-danger">
                                <i class="ti ti-trash fs-4"></i>
                            </button>
                        </div>

                        <!-- Contador -->
                        <p class="card-subtitle mb-3">
                            ${cantidadRegistrada} / ${cantidadSolicitada} registrados
                        </p>

                        <!-- Barra progreso -->
                        <div class="progress" style="height: 10px">
                            <div 
                                class="progress-bar text-bg-success" 
                                style="width: ${porcentaje}%" 
                                role="progressbar">
                                aria-valuenow="${porcentaje}"
                                aria-valuemin="0"
                                aria-valuemax="100"
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;

        contenedor.insertAdjacentHTML('beforeend', card);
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

// EVENTOS
function inicializarEventos() {
    document.querySelectorAll('.step-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            siguientePaso(Number(btn.dataset.step));
        })
    })

    document.getElementById('txtCodigoProducto').addEventListener('blur', validarProducto);
}

function siguientePaso(numero) {
    console.log(`Siguiente paso: ${numero}`);
    // cambiar boton activo
    botonesPasos.forEach(btn => {
        btn.classList.toggle('active', Number(btn.dataset.step) === numero);
    });

    // mostrar contenido correspondientes
    contenidosPasos.forEach(contenido => {
        contenido.classList.toggle('d-none', contenido.id != `step-${numero}`);
    });
}

// VALIDACIONES
async function validarProducto() {
    const idGuia = document.getElementById('txtIdGuia').value;
    const codigo = document.getElementById('txtCodigoProducto').value.trim();
    const nombre = document.getElementById('txtNombreProducto');
    const unidad = document.getElementById('txtUnidadMedida');

    console.log(`idGuia: ${idGuia}, codProducto: ${codigo}`);

    nombre.value = '';
    unidad.value = '';

    if (!codigo) true;

    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/ProductoApi/VerificarProductoEnGuia/${idGuia}/${encodeURIComponent(codigo)}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();        

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al validad código de producto')
        }

        if (resultado.exito) {
            const producto = resultado.datos;

            console.log(producto);
            console.log(resultado.mensaje);

            nombre.value = producto.nombre;
            unidad.value = producto.codigoUniMedida;
        }
    } catch (error) {
        console.error('Error: ', error.message);
    }
}