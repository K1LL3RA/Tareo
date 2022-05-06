using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Vistas
{
    public class VConceptoValorizacionModel
    {
        public int Agrupador { get; set; }
        public string Concepto { get; set; }
        public string TipoConcepto { get; set; }
        public int Cantidad { get; set; }
        public double MontoFacturado { get; set; }
    }
}
