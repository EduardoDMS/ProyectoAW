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
        const response = await fetch(`${API_BASE_URL}/api/guias/${idGuia}`, {
            credentials: "include"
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
        }

    } catch (error) {
        console.error('Error: ', error.mensaje);
    }
}
// INICIALIZAR DATOS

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
        const response = await fetch(`${API_BASE_URL}/api/movimientos-stock/guias/${idGuia}/productos/por-codigo/?codigo=${codigo}`, {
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

            nombre.value = producto.nombre;
            unidad.value = producto.codigoUnidadMedida;
        }
    } catch (error) {
        console.error('Error: ', error.message);
    }
}