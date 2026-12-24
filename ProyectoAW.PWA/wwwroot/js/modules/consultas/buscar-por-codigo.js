document.addEventListener('DOMContentLoaded', () => {
    // dentro colocar los metodos q deseas cargar de este js
    const btnBuscar = document.getElementById('btnBuscar');
    const txtCodigo = document.getElementById('txtCodigo');

    btnBuscar.addEventListener('click', () => {
        obtenerDetallesViaCodigoDeProducto(txtCodigo.value);
    });

});

async function obtenerDetallesViaCodigoDeProducto(codProducto) {
    const contenedor = document.getElementById('contenedorResultados');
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
        contenedor.textContent = error.message;
    }
}

async function obtenerDetallesViaUbicacion(codUbicacion) {

    const contenedor = document.getElementById('contenedorResultados');
    const template = document.getElementById('templateUbicacion');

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

