// VARIABLES GLOBALES
let tablaExistencias;

// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    inicializarTabla();

    cargarAlmacenesSelect();

    inicializarEventos();
});

// CONFIGURACIÓN DE TABULATOR
function inicializarTabla() {
    tablaExistencias = new Tabulator('#tblExistencias', {
        // layout: 'fitColumns',
        placeholder: 'No hay movimientos registrados',

        columnDefaults: {
            headerHozAlign: 'center',
            hozAlign: 'center'
        },

        columns: [
            { title: 'Código producto', field: 'codigoProducto' },
            { title: 'Descripción', field: 'nombreProducto' },
            { title: 'Ubicación', field: 'codigoUbicacion' },
            { title: 'Stock', field: 'cantidadUbicacion' },
            { title: 'Stock total', field: 'stockActual' },
            { title: 'Stock comprometido', field: 'stockComprometido' },
            { title: 'Stock disponible', field: 'stockDisponible' },
            { title: 'Unidad de medida', field: 'unidadMedida' },
            { title: 'Último registro', field: 'fechaUltimoRegistro' }
        ]
    });
}

// CARGA DE DATOS
async function cargarExistencias() {
    const contenedor = document.getElementById('divTblExistencias');
    const idAlmacen = document.getElementById('slcAlmacen').value;
    
    if (idAlmacen == 0) {
        alert("Seleccione un almacén");
        contenedor.classList.add('d-none');
        return;
    }

    try {
        const response = await fetch(`/api/movimientos-stock/existencias/${idAlmacen}`);

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar las existencias');
        }

        if (resultado.exito) {
            const existencias = resultado.datos;
            console.log(existencias);

            tablaExistencias.setData(existencias);
            contenedor.classList.remove('d-none');
        }

    } catch (error) {
        console.error('Error: ', error.message);
    }
}

// Selects
async function cargarAlmacenesSelect() {
    try {
        const response = await fetch('/api/AlmacenApi');

        const resultado = await response.json();

        if (!response.ok) {
            throw new Error(resultado.mensaje || 'Error al cargar los almacenes');
        }

        if (resultado.exito) {
            const almacenes = resultado.datos;
            const selectAlmacen = document.getElementById('slcAlmacen');

            selectAlmacen.innerHTML = '<option value="0">Ninguno</option>';

            // Recorrer los almacenes
            almacenes.forEach(almacen => {
                const option = document.createElement('option');

                option.value = almacen.idAlmacen;
                option.textContent = almacen.nombre;

                selectAlmacen.appendChild(option);
            });
        }

    } catch (error) {
        console.error('Error: ', error.message);
    }
}

// EVENTOS
function inicializarEventos() {
    document.getElementById('slcAlmacen').addEventListener('change', cargarExistencias);

    document.getElementById('txtBuscarExistencias').addEventListener('input', filtrarExistencias);
    document.getElementById('btnLimpiarFiltros').addEventListener('click', limpiarFiltros);
}

// FILTROS
function filtrarExistencias() {
    const busqueda = document.getElementById('txtBuscarExistencias').value.trim();

    const filtros = [];

    if (busqueda !== "") {
        filtros.push([
            { field: 'codigoProducto', type: 'like', value: busqueda },
            { field: 'nombreProducto', type: 'like', value: busqueda },
            { field: 'codigoUbicacion', type: 'like', value: busqueda },
            { field: 'unidadMedida', type: 'like', value: busqueda }
        ]);
    }

    tablaExistencias.setFilter(filtros);
}

function limpiarFiltros() {
    document.getElementById('txtBuscarExistencias').value = "";

    tablaExistencias.clearFilter();
}