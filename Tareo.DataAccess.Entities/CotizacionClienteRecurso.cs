using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class CotizacionClienteRecurso: AuditoriaBase
    {
        public int Cod_Cotizacion_Cliente { get; set; }
        public int Cod_Recurso { get; set; }
        public int Cod_Cargo_Recurso { get; set; }
        public int Cod_Tipo_Precio { get; set; }
        public double Precio { get; set; }
        public bool Vigente { get; set; }
        public int? Cantidad_Meses { get; set; }
        public string Observacion { get; set; }
        public DateTime? Fecha_Fin_Vigencia { get; set; }
        public Recurso Recurso { get; set; }
        public CotizacionCliente CotizacionCliente { get; set; }
        public CargoRecurso CargoRecurso { get; set; }
        public TipoPrecio TipoPrecio { get; set; }
    }
}
