using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.TareoConceptoCotizacion
{
    public class TareoConceptoCotizacionDTO: AuditoriaBaseDTO
    {
        public int CodTareo { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodConcepto { get; set; }
        public int Cantidad { get; set; }
        public double? MontoTotal { get; set; }
    }
}
