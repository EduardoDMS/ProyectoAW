// VARIABLES GLOBALES
let tablaMovimientos;

// INICIALIZACION
document.addEventListener('DOMContentLoaded', () => {
    inicializarTabla();
    cargarMovimientos();

    inicializarEventos();
});

// CONFIGURACIÓN DE TABULATOR
function inicializarTabla() {
    tablaMovimientos = new Tabulator('#tblMovimientos', {
        // layout: 'fitColumns',
        placeholder: 'No hay movimientos registrados',

        columnDefaults: {
            headerHozAlign: 'center',
            hozAlign: 'center'
        },

        columns: [
            { title: 'Guía', field: 'numeroGuia' },
            { title: 'Motivo', field: 'motivoGuia' },
            { title: 'Operación', field: 'operacion' },
            { title: 'Código producto', field: 'codigoProducto' },
            { title: 'Descripción', field: 'producto' },
            { title: 'Origen', field: 'origen' },
            { title: 'Destino', field: 'destino' },
            { title: 'Cantidad esperada', field: 'cantidadEsperada' },
            { title: 'Cantidad enviada', field: 'cantidad' },
            { title: 'Diferencia', field: 'cantidadDiferenciada' },
            { title: 'Operador', field: 'operador' },
            { title: 'Observación', field: 'observacion' },
            { title: 'Fecha / Hora', field: 'fchMovimiento' }
        ]
    });
}

// CARGA DE DATOS
async function cargarMovimientos() {
    try {
        const response = await fetch('/api/movimientos-stock');

        const resultado = await response.json();

        if (!response.ok || !resultado.exito) {
            throw new Error(resultado.mensaje || 'Error al cargar los movimientos');
        }

        const movimientos = resultado.datos;
        console.log(movimientos);

        tablaMovimientos.setData(movimientos);

    } catch (error) {
        console.error('Error: ', error.message);
    }
}
// EVENTOS
function inicializarEventos() {
    document.getElementById('txtBuscarMovimiento').addEventListener('input', filtrarMovimiento);
    document.getElementById('slcOperacionFiltro').addEventListener('change', filtrarMovimiento);
    document.getElementById('btnLimpiarFiltros').addEventListener('click', limpiarFiltros);
}

// FILTROS
function filtrarMovimiento() {
    const busqueda = document.getElementById('txtBuscarMovimiento').value.trim();
    const operacion = document.getElementById('slcOperacionFiltro').value;

    const filtros = [];

    if (busqueda !== "") {
        filtros.push([
            { field: 'numeroGuia', type: 'like', value: busqueda },
            { field: 'motivoGuia', type: 'like', value: busqueda },
            { field: 'codigoProducto', type: 'like', value: busqueda },
            { field: 'producto', type: 'like', value: busqueda },
            { field: 'origen', type: 'like', value: busqueda },
            { field: 'destino', type: 'like', value: busqueda },
            { field: 'operador', type: 'like', value: busqueda },
            { field: 'observacion', type: 'like', value: busqueda },
        ]);
    }

    if (operacion !== "0") {
        filtros.push({
            field: 'idTipoOperacion',
            type: '=',
            value: operacion
        });
    }

    tablaMovimientos.setFilter(filtros);
}

function limpiarFiltros() {
    document.getElementById('txtBuscarMovimiento').value = "";
    document.getElementById('slcOperacionFiltro').value = 0;

    tablaMovimientos.clearFilter();
}