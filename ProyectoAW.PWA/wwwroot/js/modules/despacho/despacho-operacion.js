// VARIABLES GLOBALES
const botonesPasos = document.querySelectorAll('.step-btn');
const contenidosPasos = document.querySelectorAll('.step-content');

// TEMPORAL
let productosGuia = [];
let productosUbicacion = [];
let productosResumen = [];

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

        // SERÁ OTRO ENDPOINT
        const response = await fetch(`${API_BASE_URL}/api/guias/salida/${idGuia}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al cargar la guía');
        }

        const guia = resultado.datos;

        console.log(guia);

        document.getElementById('txtIdGuia').value = guia.idGuia;
        document.getElementById('txtNumeroGuia').textContent = guia.numeroGuia;

        renderizarGuia(guia);

        if (guia.estado == "En proceso") {
            // Consultar avance de recepcion
            const avance = await inicializarOperacion(idGuia);

            // Consultar resumen de despacho
            const resumen = await obtenerResumenDespacho(idGuia);

            // Renderizar avance preparacion
            renderizarCardsProductoPreparacion(guia.detalles, avance.productos);

            // Renderizar avance ubicacion
            renderizarCardsProductoUbicacion(avance.despachos);

            // Renderizar resumen productos
            renderizarCardsResumenProducto(resumen);

        } else {
            renderizarCardsProductoPreparacion(guia.detalles);
            renderizarCardsProductoUbicacion([]);
            renderizarCardsResumenProducto([]);
        }       

    } catch(error) {
        console.error('Error: ', error.message);
    }
}

async function inicializarOperacion(idGuia) {
    try {
        const token = localStorage.getItem('token');

        const response = await fetch(
            `${API_BASE_URL}/api/guias/ContinuarOperacionSalida/${idGuia}`,
            {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${token}`
                },
                credentials: 'include'
            }
        );

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'No se pudo obtener el avance de la guía');
        }

        console.log(resultado);

        return resultado.datos;

    } catch (error) {
        console.error('Error: ', error.message);
        alert(error.message);
    }
}

async function obtenerResumenDespacho(idGuia) {
    try {
        const token = localStorage.getItem('token');

        const response = await fetch(
            `${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/salida/resumen`,
            {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${token}`
                },
                credentials: 'include'
            }
        );

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'No se pudo obtener el resumen de la guía');
        }

        console.log(resultado);

        //renderizarCardsResumenProducto(resultado.datos.productos);
        return resultado.datos;

    } catch (error) {
        console.error('Error: ', error.message);
        alert(error.message);
    }
}

// INICIALIZAR DATOS
// -- Modal --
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

        // Producto
        const tdProducto = document.createElement('td');

        const pProducto = document.createElement('p');
        pProducto.className = 'mb-0 fw-normal fs-4';
        pProducto.textContent = `${detalle.codProducto} / ${detalle.producto}`;

        tdProducto.appendChild(pProducto);

        // Cantidad
        const tdCantidad = document.createElement('td');

        const pCantidad = document.createElement('p');
        pCantidad.className = 'mb-0 fw-normal fs-4 text-center';
        pCantidad.textContent = detalle.cantidad;

        tdCantidad.appendChild(pCantidad);

        // Ubicaciones
        const tdUbicacion = document.createElement('td');

        const ubicaciones = detalle.ubicacionesAlmacen || [];

        if (ubicaciones.length > 0) {

            ubicaciones.forEach(ubicacion => {
                const divUbicacion = document.createElement('div');
                divUbicacion.className = 'd-flex align-items-center justify-content-between gap-2 mb-1';

                const spanCodigo = document.createElement('span');
                //spanCodigo.className = 'badge bg-light-primary text-primary';
                spanCodigo.className = 'mb-0 fw-normal fs-4 text-center';
                spanCodigo.textContent = ubicacion.codigoUbicacion;

                const spanCantidad = document.createElement('span');
                spanCantidad.className = 'fs-3 text-muted';
                spanCantidad.textContent = `Cant. ${ubicacion.cantidad}`;

                divUbicacion.appendChild(spanCodigo);
                //divUbicacion.appendChild(spanCantidad);

                tdUbicacion.appendChild(divUbicacion);
            });

        } else {
            tdUbicacion.textContent = 'Sin ubicaciones asignadas';
            tdUbicacion.className = 'text-muted';
        }

        fila.appendChild(tdProducto);
        fila.appendChild(tdCantidad);
        fila.appendChild(tdUbicacion);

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

// -- Cards Preparacion --
function renderizarCardsProductoPreparacion(detalles, avance=null) {
    productosGuia = (detalles || []).map(detalle => {
        const productoPreparado = avance?.find(
            p => p.idProducto === detalle.idProducto
        );

        return {
            ...detalle,
            cantidadPreparada: productoPreparado
                ? Number(productoPreparado.cantidadPreparada)
                :0
        };
    });

    console.log(productosGuia);
    actualizarCardsProductoPreparacion();
}

function actualizarCardsProductoPreparacion() {
    const contenedor = document.getElementById('contenedorProductosGuia');
    contenedor.innerHTML = '';

    if (productosGuia.length === 0) {
        contenedor.innerHTML = `
            <div class="col-12 text-center py-4">
                <p class="text-muted mb-0">
                    No hay productos registrados en esta guía
                </p>
            </div>
        `;
        return;
    }

    productosGuia.forEach(detalle => {
        const cantidadSolicitada = Number(detalle.cantidad);
        const cantidadPreparada = detalle.cantidadPreparada;

        const porcentaje = cantidadSolicitada > 0 ? Math.min((cantidadPreparada / cantidadSolicitada) * 100, 100).toFixed(2) : 0;

        console.log(cantidadPreparada, cantidadSolicitada, porcentaje);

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
                            ${cantidadPreparada} / ${cantidadSolicitada} retirados
                        </p>

                        <!-- Barra progreso -->
                        <div class="progress" style="height: 10px">
                            <div 
                                class="progress-bar text-bg-success" 
                                style="width: ${porcentaje}%" 
                                role="progressbar"
                                aria-valuenow="${porcentaje}"
                                aria-valuemin="0"
                                aria-valuemax="100">
                                ${porcentaje}%
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        `;

        contenedor.insertAdjacentHTML('beforeend', card);
    });
}

// -- Cards Zona despacho --
function renderizarCardsProductoUbicacion(detalles) {
    productosUbicacion = (detalles || []).map(detalle => ({
        ...detalle,
        cantidadUbicada: Number(detalle.cantidadDespachada) || 0
    }));

    console.log(productosUbicacion);
    actualizarCardsProductoUbicacion();
}

function actualizarCardsProductoUbicacion() {

    const contenedor = document.getElementById('contenedorProductosUbicados');
    contenedor.innerHTML = '';

    if (productosUbicacion.length === 0) {
        contenedor.innerHTML = `
            <div class="col-12 text-center py-4">
                <p class="text-muted mb-0">
                    No hay productos pendientes de ubicación
                </p>
            </div>
        `;
        return;
    }
    console.log(productosUbicacion);
    productosUbicacion.forEach(detalle => {

        const cantidadPreparada = Number(detalle.cantidadPreparada);
        const cantidadUbicada = Number(detalle.cantidadUbicada);

        const porcentaje = cantidadPreparada > 0 ? Math.min((cantidadUbicada / cantidadPreparada) * 100, 100).toFixed(2) : 0;

        console.log(cantidadUbicada, cantidadPreparada, porcentaje);

        const card = `
            <div class="col-12 d-flex align-items-stretch">
                <div class="card w-100 mb-3">
                    <div class="p-3">

                        <div class="d-flex justify-content-between">
                            <h4 class="card-title mb-1">
                                ${detalle.codProducto} / ${detalle.nombreProducto}
                            </h4>

                            <button class="btn btn-sm btn-danger">
                                <i class="ti ti-trash fs-4"></i>
                            </button>
                        </div>

                        <p class="card-subtitle mb-3">
                            ${cantidadUbicada} / ${cantidadPreparada} ubicados
                        </p>

                        <div class="progress" style="height: 10px">
                            <div class="progress-bar text-bg-success"
                                 style="width: ${porcentaje}%"
                                 role="progressbar"
                                 aria-valuenow="${porcentaje}"
                                 aria-valuemin="0"
                                 aria-valuemax="100">
                                 ${porcentaje}%
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        `;

        contenedor.insertAdjacentHTML('beforeend', card);
    });
}


// -- Cards Verificar --
function renderizarCardsResumenProducto(productos) {

    productosResumen = (productos || []).map(producto => {

        return {
            ...producto,

            cantidadEsperada: Number(producto.cantidadEsperada),
            cantidadPreparada: Number(producto.cantidadPreparada),
            diferencia: Number(producto.diferencia),

            ubicacionesOrigen: (producto.ubicacionesOrigen || []).map(ubicacion => ({
                ...ubicacion,
                cantidad: Number(ubicacion.cantidad)
            })),

            ubicacionesDespacho: (producto.ubicacionesDespacho || []).map(ubicacion => ({
                ...ubicacion,
                cantidad: Number(ubicacion.cantidad)
            }))
        };

    });

    console.log(productosResumen);

    actualizarCardsResumenProducto();
}

function actualizarCardsResumenProducto() {

    const contenedor = document.getElementById('contenedorResumenProductos');

    contenedor.innerHTML = '';

    if (productosResumen.length === 0) {
        contenedor.innerHTML = `
            <div class="col-12 text-center py-4">
                <p class="text-muted mb-0">
                    No hay productos para mostrar en el resumen
                </p>
            </div>
        `;
        return;
    }

    productosResumen.forEach(producto => {

        // Ubicaciones origen
        const ubicacionesOrigenHTML = producto.ubicacionesOrigen.length > 0
            ? producto.ubicacionesOrigen.map(ubicacion => `
                <div class="d-flex justify-content-between">
                    <p class="card-subtitle text-black fw-normal mb-1">
                        ${ubicacion.codigoUbicacion}
                    </p>
                    <p class="card-subtitle text-black fw-normal mb-1">
                        ${ubicacion.cantidad}
                    </p>
                </div>
            `).join('')
            : `
                <p class="text-muted mb-1">
                    Sin ubicaciones de origen
                </p>
            `;

        // Ubicaciones despacho
        const ubicacionesDespachoHTML = producto.ubicacionesDespacho.length > 0
            ? producto.ubicacionesDespacho.map(ubicacion => `
                <div class="d-flex justify-content-between">
                    <p class="card-subtitle text-black fw-normal mb-1">
                        ${ubicacion.codigoUbicacion}
                    </p>
                    <p class="card-subtitle text-black fw-normal mb-1">
                        ${ubicacion.cantidad}
                    </p>
                </div>
            `).join('')
            : `
                <p class="text-muted mb-1">
                    Sin ubicaciones de despacho
                </p>
            `;

        const card = `
            <div class="col-12 d-flex align-items-stretch">
                <div class="card w-100 mb-3">
                    <div class="p-3">

                        <!-- Producto -->
                        <h4 class="card-title mb-3">
                            ${producto.codigoProducto} / ${producto.nombreProducto}
                        </h4>

                        <!-- Cantidades -->
                        <div class="row mb-3">

                            <div class="col-3 text-center">
                                <p class="card-subtitle">Esperado</p>
                                <p class="card-subtitle text-black fw-normal">
                                    ${producto.cantidadEsperada}
                                </p>
                            </div>

                            <div class="col-3 text-center">
                                <p class="card-subtitle">Retirado</p>
                                <p class="card-subtitle text-black fw-normal">
                                    ${producto.cantidadPreparada}
                                </p>
                            </div>

                             <div class="col-3 text-center">
                                <p class="card-subtitle">Ubicado</p>
                                <p class="card-subtitle text-black fw-normal">
                                    ${producto.cantidadUbicada}
                                </p>
                            </div>

                            <div class="col-3 text-center">
                                <p class="card-subtitle">Diferencia</p>
                                <p class="card-subtitle text-black fw-normal">
                                    ${producto.diferencia}
                                </p>
                            </div>

                        </div>

                        <!-- Ubicaciones -->
                        <div class="row">

                            <!-- Origen -->
                            <div class="col-6">

                                <p class="card-subtitle mb-2">
                                    Ubicación origen
                                </p>

                                ${ubicacionesOrigenHTML}

                            </div>

                            <!-- Despacho -->
                            <div class="col-6">

                                <p class="card-subtitle mb-2">
                                    Ubicación despacho
                                </p>

                                ${ubicacionesDespachoHTML}

                            </div>

                        </div>

                    </div>
                </div>
            </div>
        `;

        contenedor.insertAdjacentHTML('beforeend', card);
    });
}

// EVENTOS
function inicializarEventos() {
    // Pasos
    document.querySelectorAll('.step-btn').forEach(btn => {
        btn.addEventListener('click', () => {
            siguientePaso(Number(btn.dataset.step));
        })
    })

    // Preparar
    document.getElementById('txtCodigoUbicacionOrigen').addEventListener('blur', () =>
        validarUbicacionOrigen()
    );

    document.getElementById('txtCodigoProducto').addEventListener('blur', () =>
        validarProducto('txtCodigoProducto', 'txtNombreProducto', 'txtUnidadMedida')
    );

    document.getElementById('btnPrepararProducto').addEventListener('click', prepararProducto);

    // Zona despacho
    document.getElementById('txtCodigoUbicacionDespacho').addEventListener('blur', () =>
        validarUbicacionDespacho()
    );

    document.getElementById('txtCodigoProductoUbicar').addEventListener('blur', () =>
        validarProducto('txtCodigoProductoUbicar', 'txtNombreProductoUbicar', 'txtUnidadMedidaUbicar')
    );

    document.getElementById('btnUbicarProducto').addEventListener('click', ubicarProducto);

    // Verificar
    document.getElementById('btnFinalizarDespacho').addEventListener('click', finalizarDespacho);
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

async function prepararProducto() {
    const idGuia = document.getElementById('txtIdGuia').value;
    const codUbicacionOrigen = document.getElementById('txtCodigoUbicacionOrigen').value.trim();
    const codProducto = document.getElementById('txtCodigoProducto').value.trim();
    const cantidad = Number(document.getElementById('txtCantidadRetirar').value);

    if (!idGuia || !codUbicacionOrigen || !codProducto || !Number.isInteger(cantidad) || cantidad <= 0) {
        alert('Complete correctamente los datos de la preparación');
        return;
    }

    // Verificar que el producto pertenezca a la guía
    const productoGuia = productosGuia.find(p => p.codProducto.toLowerCase() === codProducto.toLowerCase());

    if (!productoGuia) {
        alert('El producto no pertenece a esta guía');
        return;
    }

    const boton = document.getElementById('btnPrepararProducto');
    console.log(codUbicacionOrigen, codProducto, cantidad);

    try {
        boton.disabled = true;

        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/salida/preparaciones`,
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                body: JSON.stringify({
                    codigoUbicacionOrigen: codUbicacionOrigen,
                    codigoProducto: codProducto,
                    cantidad:cantidad
                }),
                credentials: 'include'
            }
        );

        const resultado = await response.json();
        console.log(resultado.mensaje);
        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al registrar el producto');
        }

        // Actualizar cantidad registrada
        productoGuia.cantidadPreparada += cantidad;

        // Actualizar cards
        actualizarCardsProductoPreparacion();

        // Consultar avance de recepcion -- REVISAR
        const avance = await inicializarOperacion(idGuia);
        // Renderizar avance ubicar
        renderizarCardsProductoUbicacion(avance.despachos);

        // Limpiar formulario
        document.getElementById('txtCodigoUbicacionOrigen').value = '';
        document.getElementById('txtCodigoProducto').value = '';
        document.getElementById('txtNombreProducto').value = '';
        document.getElementById('txtCantidadRetirar').value = '';
        document.getElementById('txtUnidadMedida').value = '';

        document.getElementById('txtCodigoUbicacionOrigen').focus();

        console.log('Preparación registrada:', resultado.datos);

    } catch (error) {
        console.error('Error:', error.message);
        alert(error.message);

    } finally {
        boton.disabled = false;
    }
}

async function ubicarProducto() {
    const idGuia = document.getElementById('txtIdGuia').value;
    const codUbicacionDestino = document.getElementById('txtCodigoUbicacionDespacho').value.trim();
    const codProducto = document.getElementById('txtCodigoProductoUbicar').value.trim();
    const cantidad = Number(document.getElementById('txtCantidadUbicar').value);

    if (!idGuia || !codUbicacionDestino || !codProducto || !Number.isInteger(cantidad) || cantidad <= 0) {
        alert('Complete correctamente los datos de la ubicación');
        return;
    }

    // Verificar que el producto pertenezca a la guía
    const productoGuia = productosUbicacion.find(p => p.codProducto.toLowerCase() === codProducto.toLowerCase());

    if (!productoGuia) {
        alert('El producto no pertenece a esta guía');
        return;
    }

    const boton = document.getElementById('btnUbicarProducto');
    console.log(codUbicacionDestino, codProducto, cantidad);

    try {
        boton.disabled = true;

        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/salida/despachos`,
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                body: JSON.stringify({
                    codigoUbicacionDespacho: codUbicacionDestino,
                    codigoProducto: codProducto,
                    cantidad: cantidad
                }),
                credentials: 'include'
            }
        );

        const resultado = await response.json();
        console.log(resultado.mensaje);

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al ubicar el producto');
        }

        // Actualizar cantidad ubicada
        console.log("PRODUCTO GUIAAA" + productoGuia);
        productoGuia.cantidadUbicada += cantidad;

        // Actualizar cards
        actualizarCardsProductoUbicacion();

        // Consultar resumen de productos -- REVISAR
        const resumen = await obtenerResumenDespacho(idGuia);
        // Renderizar avance ubicar
        renderizarCardsResumenProducto(resumen);

        // Limpiar formulario
        document.getElementById('txtCodigoUbicacionDespacho').value = '';
        document.getElementById('txtCodigoProductoUbicar').value = '';
        document.getElementById('txtNombreProductoUbicar').value = '';
        document.getElementById('txtCantidadUbicar').value = '';
        document.getElementById('txtUnidadMedidaUbicar').value = '';

        document.getElementById('txtCodigoUbicacionDespacho').focus();

        console.log('Producto ubicado:', resultado.datos);

    } catch (error) {
        console.error('Error:', error.message);
        alert(error.message);

    } finally {
        boton.disabled = false;
    }
}

async function finalizarDespacho() {
    const idGuia = document.getElementById('txtIdGuia').value;

    if (!idGuia) {
        alert('Complete correctamente los datos del registro');
        return;
    }

    const boton = document.getElementById('btnFinalizarDespacho');

    try {
        boton.disabled = true;

        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/finalizar`,
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                credentials: 'include'
            }
        );

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al finalizar la guia');
        }

        if (resultado.exito) {
            console.log(resultado.mensaje);

            window.location.href = boton.dataset.url;
        }

    } catch (error) {
        console.error('Error:', error.message);
        alert(error.message);

    } finally {
        boton.disabled = false;
    }
}

// VALIDACIONES
async function validarUbicacionOrigen() {
    const idGuia = document.getElementById('txtIdGuia').value;
    const codigo = document.getElementById('txtCodigoUbicacionOrigen').value.trim();

    console.log(`idGuia: ${idGuia}, codUbicacion: ${codigo}`);

    if (!codigo) return;

    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/guias/VerificarUbicacionEnGuia/${idGuia}/${encodeURIComponent(codigo)}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al validad código de ubicacion')
        }

        
    } catch (error) {
        console.error('Error: ', error.message);
    }
}

async function validarProducto(idCodigo, idNombre, idUnidad) {
    const idGuia = document.getElementById('txtIdGuia').value;
    const codigoInput = document.getElementById(idCodigo);
    const nombre = document.getElementById(idNombre);
    const unidad = document.getElementById(idUnidad);

    const codigo = codigoInput.value.trim();

    console.log(`idGuia: ${idGuia}, codProducto: ${codigo}`);

    nombre.value = '';
    unidad.value = '';

    if (!codigo) return;

    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/ProductoApi/VerificarProductoEnGuia/${idGuia}/${encodeURIComponent(codigo)}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al validad código de producto')
        }

        const producto = resultado.datos;

        console.log(producto);
        console.log(resultado.mensaje);

        nombre.value = producto.nombre;
        unidad.value = producto.codigoUniMedida;

    } catch (error) {
        console.error('Error: ', error.message);
    }
}

async function validarUbicacionDespacho() {
    const idGuia = document.getElementById('txtIdGuia').value;
    const codigo = document.getElementById('txtCodigoUbicacionDespacho').value.trim();

    console.log(`idGuia: ${idGuia}, codUbicacion: ${codigo}`);

    if (!codigo) return;

    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/salida/despachos/validar/${encodeURIComponent(codigo)}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al validad código de ubicacion')
        }


    } catch (error) {
        console.error('Error: ', error.message);
    }
}