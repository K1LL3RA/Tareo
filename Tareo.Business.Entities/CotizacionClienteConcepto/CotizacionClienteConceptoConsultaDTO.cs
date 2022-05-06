using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.CotizacionClienteConcepto
{
    public class CotizacionClienteConceptoConsultaDTO
    {
        public int CodCotizacionCliente { get; set; }
    }
    public class CotizacionClienteConceptoSimpleDTO: CotizacionClienteConceptoDTO
    {
        public string Concepto { get; set; }
        public string TipoConcepto { get; set; }
        public string TipoPrecio { get; set; }
    }
}
