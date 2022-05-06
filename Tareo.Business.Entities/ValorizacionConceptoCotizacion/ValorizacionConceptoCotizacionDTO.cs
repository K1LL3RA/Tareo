using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.ValorizacionConceptoCotizacion
{
    public class ValorizacionConceptoCotizacionDTO: AuditoriaBaseDTO
    {
        public int CodValorizacion { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodConcepto { get; set; }
        public int Cantidad { get; set; }
        public double? MontoTotal { get; set; }
    }
}
