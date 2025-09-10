using StockMasterPro.Modelos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockMasterPro.Repositorios
{
    public class ProductoRepository
    {
        private DatabaseHelper dbHelper;

        public ProductoRepository()
        {
            dbHelper = new DatabaseHelper();
        }

        public DataTable ObtenerTodosProductos()
        {
            string query = @"
                SELECT p.*, c.nombre as CategoriaNombre, prov.nombre as ProveedorNombre 
                FROM Productos p 
                INNER JOIN Categorias c ON p.id_categoria = c.id_categoria 
                INNER JOIN Proveedores prov ON p.id_proveedor = prov.id_proveedor 
                WHERE p.activo = 1";

            return dbHelper.ExecuteQuery(query);
        }

        public int InsertarProducto(Producto producto)
        {
            string query = @"
                INSERT INTO Productos (nombre, descripcion, id_categoria, id_proveedor, precio, costo, stock_actual, stock_minimo, codigo_barras)
                VALUES (@Nombre, @Descripcion, @IdCategoria, @IdProveedor, @Precio, @Costo, @StockActual, @StockMinimo, @CodigoBarras);
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters = {
                new SqlParameter("@Nombre", producto.Nombre),
                new SqlParameter("@Descripcion", producto.Descripcion),
                new SqlParameter("@IdCategoria", producto.IdCategoria),
                new SqlParameter("@IdProveedor", producto.IdProveedor),
                new SqlParameter("@Precio", producto.Precio),
                new SqlParameter("@Costo", producto.Costo),
                new SqlParameter("@StockActual", producto.StockActual),
                new SqlParameter("@StockMinimo", producto.StockMinimo),
                new SqlParameter("@CodigoBarras", producto.CodigoBarras)
            };

            return Convert.ToInt32(dbHelper.ExecuteScalar(query, parameters));
        }

        public int ActualizarProducto(Producto producto)
        {
            string query = @"
                UPDATE Productos 
                SET nombre = @Nombre, descripcion = @Descripcion, id_categoria = @IdCategoria, 
                    id_proveedor = @IdProveedor, precio = @Precio, costo = @Costo, 
                    stock_actual = @StockActual, stock_minimo = @StockMinimo, 
                    codigo_barras = @CodigoBarras, activo = @Activo
                WHERE id_producto = @IdProducto";

            SqlParameter[] parameters = {
                new SqlParameter("@IdProducto", producto.IdProducto),
                new SqlParameter("@Nombre", producto.Nombre),
                new SqlParameter("@Descripcion", producto.Descripcion),
                new SqlParameter("@IdCategoria", producto.IdCategoria),
                new SqlParameter("@IdProveedor", producto.IdProveedor),
                new SqlParameter("@Precio", producto.Precio),
                new SqlParameter("@Costo", producto.Costo),
                new SqlParameter("@StockActual", producto.StockActual),
                new SqlParameter("@StockMinimo", producto.StockMinimo),
                new SqlParameter("@CodigoBarras", producto.CodigoBarras),
                new SqlParameter("@Activo", producto.Activo)
            };

            return dbHelper.ExecuteNonQuery(query, parameters);
        }

        public DataTable ObtenerProductosStockCritico()
        {
            return dbHelper.ExecuteStoredProcedure("vwStockCritico");
        }

        public int RegistrarMovimiento(Movimiento movimiento)
        {
            return dbHelper.ExecuteNonQuery(
                "sp_RegistrarMovimiento",
                new SqlParameter[] {
                    new SqlParameter("@id_producto", movimiento.IdProducto),
                    new SqlParameter("@tipo", movimiento.Tipo),
                    new SqlParameter("@cantidad", movimiento.Cantidad),
                    new SqlParameter("@usuario", movimiento.Usuario),
                    new SqlParameter("@justificacion", movimiento.Justificacion),
                    new SqlParameter("@referencia", movimiento.Referencia)
                });
        }
    }
}