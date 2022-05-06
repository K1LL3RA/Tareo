using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.ValorizacionConceptoCotizacion
{
    public class ValorizacionConceptoCotizacionModel: AuditoriaBaseModel
    {
        public int CodValorizacion { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodConcepto { get; set; }
        public int Cantidad { get; set; }
    }
}
