using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.CotizacionClienteConcepto
{
    public class CotizacionClienteConceptoIndexViewModel: CotizacionClienteConceptoModel
    {
        public string Concepto { get; set; }
        public string TipoConcepto { get; set; }
        public string TipoPrecio { get; set; }
    }
}
