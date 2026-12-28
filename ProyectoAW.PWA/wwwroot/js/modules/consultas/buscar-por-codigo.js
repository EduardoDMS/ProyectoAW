let tipoConsulta = 'productos';
let consultaActual = 0;

document.addEventListener('DOMContentLoaded', () => {
    // dentro colocar los metodos q deseas cargar de este js
    const btnBuscar = document.getElementById('btnBuscar');
    const txtCodigo = document.getElementById('txtCodigo');
    const botones = document.querySelectorAll('[data-tipo]');

    function buscar() {
        if (tipoConsulta === 'productos') obtenerDetallesViaCodigoDeProducto(txtCodigo.value);
        else obtenerDetallesViaUbicacion(txtCodigo.value);
    }

    txtCodigo.addEventListener('keydown', event => {
        if (event.key === 'Enter') {
            event.preventDefault();
            buscar();
        }
    });

    botones.forEach(boton => {
        boton.addEventListener('click', () => {
            if (tipoConsulta === boton.dataset.tipo) return;
            tipoConsulta = boton.dataset.tipo;
            consultaActual++;
            botones.forEach(opcion => {
                const activo = opcion === boton;
                opcion.classList.toggle('active', activo);
                opcion.setAttribute('aria-pressed', String(activo));
            });
            document.getElementById('lblCodigo').textContent = tipoConsulta === 'productos'
                ? 'Código del producto' : 'Código de la ubicación';
            txtCodigo.value = '';
            const productos = document.getElementById('contenedorResultadosProductos');
            const ubicaciones = document.getElementById('contenedorResultadosUbicaciones');
            productos.classList.toggle('d-none', tipoConsulta !== 'productos');
            ubicaciones.classList.toggle('d-none', tipoConsulta !== 'ubicaciones');
            productos.replaceChildren();
            ubicaciones.replaceChildren();
            txtCodigo.focus();
        });
    });

    btnBuscar.addEventListener('click', () => {
        buscar();
    });

});

async function obtenerDetallesViaCodigoDeProducto(codProducto) {
    const consulta = ++consultaActual;
    const contenedor = document.getElementById('contenedorResultadosProductos');
    const template = document.getElementById('templateProducto');

    try {
        contenedor.innerHTML = "";

        if (!codProducto?.trim()) {
            contenedor.textContent = "Inrese el codigo del producto. ";
            return;
        }

        const token = localStorage.getItem('token');

        const response = await fetch(`${API_BASE_URL}/api/ProductoApi/${encodeURIComponent(codProducto.trim())}/disponibilidad`, {
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });

        const resultado = await response.json();
        if (consulta !== consultaActual) return;

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al cargar la guia');
        }

        const producto = resultado.datos;

        if (producto.almacenes.length === 0) {
            contenedor.textContent = 'El producto no tiene disponibilidad';
            return;
        }

        producto.almacenes.forEach(almacen => {
            const card = template.content.cloneNode(true);

            card.querySelector('.nombre-almacen').textContent = almacen.nombreAlmacen;

            card.querySelector('.nombre-producto').textContent = `${producto.codigo} - ${producto.nombre}`;

            card.querySelector('.stock').textContent = almacen.stockDisponible;

            const ubicaciones = card.querySelector('.ubicaciones');

            almacen.ubicaciones.forEach(ubicacion => {
                const fila = document.createElement('div');
                fila.className = 'row';
                fila.innerHTML = `
                    <div class="col-6 mb-2">
                        <p class="card-subtitle">Ubicación</p>
                        <p class="card-subtitle text-black fw-normal codigo"></p>
                    </div>

                    <div class="col-6 mb-2">
                        <p class="card-subtitle">Cantidad</p>
                        <p class="card-subtitle text-black fw-normal cantidad"></p>
                    </div>
                `;

                fila.querySelector('.codigo').textContent = ubicacion.codigoUbicacion;
                fila.querySelector('.cantidad').textContent = ubicacion.cantidad;

                ubicaciones.appendChild(fila);
            });
            contenedor.appendChild(card);
        });
    } catch (error) {
        if (consulta === consultaActual) contenedor.textContent = error.message;
    }
}

async function obtenerDetallesViaUbicacion(codUbicacion) {
    const consulta = ++consultaActual;
    const contenedor = document.getElementById('contenedorResultadosUbicaciones');
    const template = document.getElementById('templateUbicacion');
    const templateProducto = document.getElementById('templateProductoEnUbicacion');

    try {
        contenedor.replaceChildren();
        if (!codUbicacion?.trim()) {
            contenedor.textContent = 'Ingrese el código de la ubicación.';
            return;
        }

        const token = localStorage.getItem('token');
        const response = await fetch(`${API_BASE_URL}/api/UbicacionApi/${encodeURIComponent(codUbicacion.trim())}/stock`, {
            headers: { 'Authorization': `Bearer ${token}` }
        });
        const resultado = await response.json();
        if (consulta !== consultaActual) return;
        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'No se pudo consultar la ubicación.');
        }

        const ubicacion = resultado.datos;
        const card = template.content.cloneNode(true);
        card.querySelector('.nombre-almacen').textContent = ubicacion.nombreAlmacen;
        card.querySelector('.nombre-Ubicacion').textContent = `${ubicacion.codigoUbicacion} - ${ubicacion.nombreUbicacion}`;
        const productos = card.querySelector('.productos');

        if (!ubicacion.productos?.length) {
            productos.textContent = 'Esta ubicación no tiene productos con stock.';
        } else {
            ubicacion.productos.forEach(producto => {
                const fila = templateProducto.content.cloneNode(true);
                fila.querySelector('.codigo').textContent = `${producto.codigoProducto} - ${producto.nombreProducto}`;
                fila.querySelector('.cantidad').textContent = producto.stock;
                productos.appendChild(fila);
            });
        }
        contenedor.appendChild(card);
    } catch (error) {
        if (consulta === consultaActual) contenedor.textContent = error.message;
    }
}

function mostrarCampo(idContenedor, idTexto, valor) {
    const contenedor = document.getElementById(idContenedor);
    const elemento = document.getElementById(idTexto);

    if (valor != null && valor != undefined && String(valor).trim() !== '') {
        elemento.textContext = valor;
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

