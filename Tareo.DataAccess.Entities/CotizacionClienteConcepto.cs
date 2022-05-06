using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class CotizacionClienteConcepto: AuditoriaBase
    {
        public int Cod_Cotizacion_Cliente { get; set; }
        public int Cod_Concepto { get; set; }
        public string Cod_Tipo_Concepto { get; set; }
        public int? Cod_Tipo_Precio { get; set; }
        public double Precio { get; set; }
        public bool Vigente { get; set; }
        public int? Cantidad_Meses { get; set; }
        public DateTime? Fecha_Fin_Vigencia { get; set; }
        public Concepto Concepto { get; set; }
        public TipoConcepto TipoConcepto { get; set; }
        public TipoPrecio TipoPrecio { get; set; }
    }
}
