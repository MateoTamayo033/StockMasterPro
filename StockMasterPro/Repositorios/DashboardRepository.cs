using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockMasterPro.Repositorios
{
    public class DashboardRepository
    {
        private DatabaseHelper dbHelper;

        public DashboardRepository()
        {
            dbHelper = new DatabaseHelper();
        }

        // Obtener estadísticas del dashboard
        public DataTable GetEstadisticasDashboard()
        {
            string query = @"
                SELECT 
                    (SELECT COUNT(*) FROM Productos WHERE activo = 1) as TotalProductos,
                    (SELECT COUNT(*) FROM Productos WHERE stock_actual <= stock_minimo AND activo = 1) as ProductosStockCritico,
                    (SELECT COUNT(*) FROM Proveedores WHERE activo = 1) as TotalProveedores,
                    (SELECT COUNT(*) FROM Movimientos WHERE CAST(fecha AS DATE) = CAST(GETDATE() AS DATE)) as MovimientosHoy,
                    (SELECT SUM(stock_actual * precio) FROM Productos WHERE activo = 1) as ValorTotalInventario,
                    (SELECT COUNT(*) FROM Usuarios WHERE activo = 1) as TotalUsuarios";

            return dbHelper.ExecuteQuery(query);
        }

        // Obtener productos con stock crítico
        public DataTable GetProductosStockCritico()
        {
            string query = @"
                SELECT TOP 5 
                    p.nombre, 
                    p.stock_actual, 
                    p.stock_minimo,
                    c.nombre as categoria
                FROM Productos p
                INNER JOIN Categorias c ON p.id_categoria = c.id_categoria
                WHERE p.stock_actual <= p.stock_minimo AND p.activo = 1
                ORDER BY p.stock_actual ASC";

            return dbHelper.ExecuteQuery(query);
        }

        // Obtener últimos movimientos
        public DataTable GetUltimosMovimientos()
        {
            string query = @"
                SELECT TOP 10 
                    m.fecha,
                    p.nombre as producto,
                    CASE m.tipo 
                        WHEN 'E' THEN 'Entrada' 
                        WHEN 'S' THEN 'Salida' 
                        WHEN 'A' THEN 'Ajuste' 
                    END as tipo,
                    m.cantidad,
                    m.usuario,
                    m.referencia
                FROM Movimientos m
                INNER JOIN Productos p ON m.id_producto = p.id_producto
                ORDER BY m.fecha DESC";

            return dbHelper.ExecuteQuery(query);
        }

        // Obtener valor de inventario por categoría
        public DataTable GetInventarioPorCategoria()
        {
            string query = @"
                SELECT 
                    c.nombre as categoria,
                    COUNT(p.id_producto) as cantidad_productos,
                    SUM(p.stock_actual) as total_stock,
                    SUM(p.stock_actual * p.precio) as valor_total
                FROM Categorias c
                LEFT JOIN Productos p ON c.id_categoria = p.id_categoria AND p.activo = 1
                WHERE c.activo = 1
                GROUP BY c.nombre
                ORDER BY valor_total DESC";

            return dbHelper.ExecuteQuery(query);
        }
    }
}