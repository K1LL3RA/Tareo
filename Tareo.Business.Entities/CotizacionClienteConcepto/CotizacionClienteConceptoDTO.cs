using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.CotizacionClienteConcepto
{
    public class CotizacionClienteConceptoDTO: AuditoriaBaseDTO
    {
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
