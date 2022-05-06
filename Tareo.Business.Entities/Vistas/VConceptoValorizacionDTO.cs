using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Vistas
{
    public class VConceptoValorizacionDTO
    {
        public int Agrupador { get; set; }
        public string Concepto { get; set; }
        public string TipoConcepto { get; set; }
        public int Cantidad { get; set; }
        public double MontoFacturado { get; set; }
    }
}
