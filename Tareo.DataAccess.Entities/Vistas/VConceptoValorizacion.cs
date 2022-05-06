using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Entities.Vistas
{
    public class VConceptoValorizacion
    {
        public int Agrupador { get; set; }
        public string Concepto { get; set; }
        public string Tipo_Concepto { get; set; }
        public int Cantidad { get; set; }
        public double Monto_Facturado { get; set; }
    }
}
