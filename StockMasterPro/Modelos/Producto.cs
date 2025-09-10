using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockMasterPro.Modelos
{
    public class Producto
    {
        public int IdProducto { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }
        public decimal Precio { get; set; }
        public decimal Costo { get; set; }
        public int StockActual { get; set; }
        public int StockMinimo { get; set; }
        public string CodigoBarras { get; set; }
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        public DateTime FechaActualizacion { get; set; }

        // Propiedades de navegación
        public string CategoriaNombre { get; set; }
        public string ProveedorNombre { get; set; }
    }
}
