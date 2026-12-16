using ProyectoAW.Modules.Maestros.Productos.Entities;
using ProyectoAW.Modules.Stocks.Entities;

namespace ProyectoAW.Modules.Maestros.Productos.Repositories;

public interface IProductoRepository
{
    Task<List<Producto>> ObtenerTodosAsync();
    Task<Producto?> ObtenerPorIdAsync(int id);
    Task<Producto?> ObtenerPorCodigoAsync(string codigo);
    Task<Producto?> ObtenerProductoPorCodigoAsync(int idGuia, string codigo);
    Task CrearAsync(Producto producto);
    Task ActualizarAsync(Producto producto);
    Task<bool> TieneMovimientosAsociadosAsync(int idProducto);
    Task<bool> TieneStockAsociadoAsync(int idProducto);
    Task EliminarProductoAsync(Producto producto);
    Task<List<Producto>> ObtenerProductosXAlmacenAsync(int idAlmacenOrigen);
    Task<List<StockUbicacion>> ListarStockPorProductoAsync(int idProducto);
    Task<List<StockAlmacen>> ListarStockAlmacenPorProductoAsync(int idProducto);
}
