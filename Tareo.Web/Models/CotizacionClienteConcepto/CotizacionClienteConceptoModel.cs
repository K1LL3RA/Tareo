using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.CotizacionClienteConcepto
{
    public class CotizacionClienteConceptoModel: AuditoriaBaseModel
    {
        public string KeyCotizacionCliente { get; set; }
        public string KeyConcepto { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodConcepto { get; set; }
        public string CodTipoConcepto { get; set; }
        public int? CodTipoPrecio { get; set; }
        public double Precio { get; set; }
        public bool Vigente { get; set; }
        public int? CantidadMeses { get; set; }
        public DateTime? FechaFinVigencia { get; set; }
    }
}
