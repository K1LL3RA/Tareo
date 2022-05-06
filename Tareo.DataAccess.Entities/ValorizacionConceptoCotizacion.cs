using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class ValorizacionConceptoCotizacion: AuditoriaBase
    {
        public int Cod_Valorizacion { get; set; }
        public int Cod_Cotizacion_Cliente { get; set; }
        public int Cod_Concepto { get; set; }
        public int Cantidad { get; set; }
        public double? Monto_Total { get; set; }
    }
}
