using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockMasterPro.Modelos
{
    public class Movimiento
    {
        public int IdMovimiento { get; set; }
        public int IdProducto { get; set; }
        public string Tipo { get; set; } // E=Entrada, S=Salida, A=Ajuste
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; }
        public string Justificacion { get; set; }
        public string Referencia { get; set; }

        // Propiedades de navegación
        public string ProductoNombre { get; set; }
    }
}
