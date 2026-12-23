// VARIABLES GLOBALES
const botonesPasos = document.querySelectorAll('.step-btn');
const contenidosPasos = document.querySelectorAll('.step-content');

// TEMPORTAL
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

        const response = await fetch(`${API_BASE_URL}/api/guias/${idGuia}`, {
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
        document.getElementById('txtIdAlmacenDestino').value = guia.idAlmacenDestino;
        document.getElementById('txtNumeroGuia').textContent = guia.numeroGuia;

        renderizarGuia(guia);

        if (guia.estado === "En proceso") {
            // Consultar avance de recepcion
            const avance = await inicializarOperacion(idGuia);

            // Consultar resumen de productos
            const resumen = await obtenerResumenRecepcion(idGuia);

            // Renderizar avance registro
            renderizarCardsProductoRegistro(guia.detalles, avance.productos);

            // Renderizar avance ubicar
            renderizarCardsProductoUbicacion(avance.ubicaciones);

            // Renderizar resumen productos
            renderizarCardsResumenProducto(resumen);

        } else {
            renderizarCardsProductoRegistro(guia.detalles);
            renderizarCardsProductoUbicacion([]);
            renderizarCardsResumenProducto([]);
        }    

    } catch (error) {
        console.error('Error: ', error.message);
    }
}

async function inicializarOperacion(idGuia) {
    try {
        const token = localStorage.getItem('token');

        const response = await fetch(
            `${API_BASE_URL}/api/guias/ObtenerDetalleProductoXUbicacion/${idGuia}`,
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

async function obtenerResumenRecepcion(idGuia) {
    try {
        const token = localStorage.getItem('token');

        const response = await fetch(
            `${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/entrada/resumen`,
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
        return resultado.datos.productos;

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

// -- Cards Registro --
function renderizarCardsProductoRegistro(detalles, avance=null) {
    productosGuia = (detalles || []).map(detalle => {
        const productoRegistrado = avance?.find(
            p => p.idProducto === detalle.idProducto
        );

        return {
            ...detalle,
            cantidadRegistrada: productoRegistrado
                ? Number(productoRegistrado.cantidadRegistrada)
                : 0
        };
    });

    console.log(productosGuia);
    actualizarCardsProductoRegistro();
}

function actualizarCardsProductoRegistro() {
    const contenedor = document.getElementById('contenedorProductosGuia');
    contenedor.innerHTML = '';

    if (productosGuia.length===0) {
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
        const cantidadRegistrada = detalle.cantidadRegistrada;

        const porcentaje = cantidadSolicitada > 0 ? Math.min((cantidadRegistrada / cantidadSolicitada) * 100, 100).toFixed(2) : 0;

        console.log(cantidadRegistrada, cantidadSolicitada, porcentaje);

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

// -- Cards Ubicacion --
function renderizarCardsProductoUbicacion(detalles) {
    productosUbicacion = (detalles || []).map(detalle => ({
        ...detalle,
        cantidadUbicada: Number(detalle.cantidadUbicada) || 0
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

    productosUbicacion.forEach(detalle => {

        const cantidadRecibida = Number(detalle.cantidadRecibida);
        const cantidadUbicada = Number(detalle.cantidadUbicada);

        const porcentaje = cantidadRecibida > 0 ? Math.min((cantidadUbicada / cantidadRecibida) * 100, 100).toFixed(2) : 0;

        console.log(cantidadUbicada, cantidadRecibida, porcentaje);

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
                            ${cantidadUbicada} / ${cantidadRecibida} ubicados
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
            cantidadRecibida: Number(producto.cantidadRecibida),
            cantidadUbicada: Number(producto.cantidadUbicada),
            diferencia: Number(producto.diferencia),

            ubicaciones: (producto.ubicaciones || []).map(ubicacion => ({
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

        const ubicacionesHTML = producto.ubicaciones.length > 0
            ? producto.ubicaciones.map(ubicacion => `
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
                    Sin ubicaciones asignadas
                </p>
            `;

        const pendienteUbicacion = producto.cantidadRecibida - producto.cantidadUbicada;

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
                                <p class="card-subtitle">Recibido</p>
                                <p class="card-subtitle text-black fw-normal">
                                    ${producto.cantidadRecibida}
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
                            <div class="col-12">

                                <p class="card-subtitle mb-2">
                                    Ubicaciones destino
                                </p>

                                ${ubicacionesHTML}

                            </div>
                        </div>

                        ${pendienteUbicacion > 0 ? `
                            <div class="mt-2">
                                <span class="badge bg-warning text-dark">
                                    Pendiente de ubicar: ${pendienteUbicacion}
                                </span>
                            </div>
                        ` : ''}

                        ${producto.esProductoExtra ? `
                            <div class="mt-2">
                                <span class="badge bg-info text-dark">
                                    Producto extra
                                </span>
                            </div>
                        ` : ''}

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

    // Recepcionar
    document.getElementById('txtCodigoProducto').addEventListener('blur', () =>
        validarProducto('txtCodigoProducto','txtNombreProducto','txtUnidadMedida')
    );
    document.getElementById('btnRegistrarProducto').addEventListener('click', registrarProducto);

    // Ubicar
    document.getElementById('txtCodigoUbicacion').addEventListener('blur', validadUbicacion);
    document.getElementById('txtCodigoProductoUbicar').addEventListener('blur', () =>
        validarProducto('txtCodigoProductoUbicar', 'txtNombreProductoUbicar', 'txtUnidadMedidaUbicar')
    );
    document.getElementById('btnUbicarProducto').addEventListener('click', registrarUbicacion);

    // Finalizar
    document.getElementById('btnFinalizarRecepcion').addEventListener('click', finalizarRecepcion);
}

function siguientePaso(numero) {
    // console.log(`Siguiente paso: ${numero}`);
    // cambiar boton activo
    botonesPasos.forEach(btn => {
        btn.classList.toggle('active', Number(btn.dataset.step) === numero);
    });

    // mostrar contenido correspondientes
    contenidosPasos.forEach(contenido => {
        contenido.classList.toggle('d-none', contenido.id != `step-${numero}`);
    });
}

async function registrarProducto() {
    const idGuia = document.getElementById('txtIdGuia').value;
    const codigo = document.getElementById('txtCodigoProducto').value.trim();
    const cantidad = Number(document.getElementById('txtCantidadRecibida').value);

    if (!idGuia || !codigo || !Number.isInteger(cantidad) || cantidad <= 0) {
        alert('Complete correctamente los datos del registro');
        return;
    }

    // Verificar que el producto pertenezca a la guía
    const productoGuia = productosGuia.find(p => p.codProducto.toLowerCase() === codigo.toLowerCase());

    if (!productoGuia) {
        alert('El producto no pertenece a esta guía');
        return;
    }

    const boton = document.getElementById('btnRegistrarProducto');
    console.log(codigo, cantidad);

    try {
        boton.disabled = true;

        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/entrada/recepciones`,
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                body: JSON.stringify({
                    codigoProducto: codigo,
                    cantidadRecibida: cantidad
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
        productoGuia.cantidadRegistrada += cantidad;

        // Actualizar cards
        actualizarCardsProductoRegistro();

        // Consultar avance de recepcion -- REVISAR
        const avance = await inicializarOperacion(idGuia);
        // Renderizar avance ubicar
        renderizarCardsProductoUbicacion(avance.ubicaciones);

        // Limpiar formulario
        document.getElementById('txtCodigoProducto').value = '';
        document.getElementById('txtNombreProducto').value = '';
        document.getElementById('txtCantidadRecibida').value = '';
        document.getElementById('txtUnidadMedida').value = '';

        document.getElementById('txtCodigoProducto').focus();

        console.log('Recepción registrada:', resultado.datos);

    } catch (error) {
        console.error('Error:', error.message);
        alert(error.message);

    } finally {
        boton.disabled = false;
    }
}

async function registrarUbicacion() {
    // idGuia, idProducto, codigoUbicacionDestino, cantidad
    const idGuia = document.getElementById('txtIdGuia').value;
    const codProducto = document.getElementById('txtCodigoProductoUbicar').value.trim();
    const codUbicacionDestino = document.getElementById('txtCodigoUbicacion').value.trim();
    const cantidad = Number(document.getElementById('txtCantidadUbicar').value);

    if (!idGuia || !codProducto || !codUbicacionDestino || !Number.isInteger(cantidad) || cantidad <= 0) {
        alert('Complete correctamente los datos del registro');
        return;
    }

    // Verificar que el producto pertenezca a la guía
    const productoGuia = productosUbicacion.find(p => p.codProducto.toLowerCase() === codProducto.toLowerCase());

    if (!productoGuia) {
        alert('El producto no pertenece a esta guía');
        return;
    }

    const boton = document.getElementById('btnUbicarProducto');
    console.log(codProducto, cantidad, codUbicacionDestino);

    try {
        boton.disabled = true;

        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/entrada/recepciones/${codProducto}/ubicaciones`,
            {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'Authorization': `Bearer ${token}`
                },
                body: JSON.stringify({
                    codigoUbicacionDestino: codUbicacionDestino,
                    cantidad: cantidad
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
        productoGuia.cantidadUbicada += cantidad;

        // Actualizar cards
        actualizarCardsProductoUbicacion();

        // Consultar resumen de productos -- REVISAR
        const resumen = await obtenerResumenRecepcion(idGuia);
        // Renderizar resumen productos
        renderizarCardsResumenProducto(resumen);

        // Limpiar formulario
        document.getElementById('txtCodigoUbicacion').value = '';
        document.getElementById('txtCodigoProductoUbicar').value = '';
        document.getElementById('txtNombreProductoUbicar').value = '';
        document.getElementById('txtCantidadUbicar').value = '';
        document.getElementById('txtUnidadMedidaUbicar').value = '';

        document.getElementById('txtCodigoUbicacion').focus();

        console.log('Producto ubicado:', resultado.datos);

    } catch (error) {
        console.error('Error:', error.message);
        alert(error.message);

    } finally {
        boton.disabled = false;
    }
}

async function finalizarRecepcion() {
    const idGuia = document.getElementById('txtIdGuia').value;

    if (!idGuia) {
        alert('Complete correctamente los datos del registro');
        return;
    }

    const boton = document.getElementById('btnFinalizarRecepcion');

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

async function validadUbicacion() {
    const idGuia = document.getElementById('txtIdGuia').value;
    const idAlmacenDestino = document.getElementById('txtIdAlmacenDestino').value;
    const codigo = document.getElementById('txtCodigoUbicacion').value.trim();

    console.log(`idGuia: ${idGuia}, idAlmacenDestino: ${idAlmacenDestino}, codUbicacion: ${codigo}`);

    if (!codigo) return;

    try {
        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/UbicacionApi/comprobar-ubicacion/${codigo}/almacen/${idAlmacenDestino}`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al validad código de ubicación');
        }

        const ubicacion = resultado.datos;

        console.log(ubicacion);
        console.log(resultado.mensaje);

    } catch (error){
        console.error('Error: ', error.message);
    }
}