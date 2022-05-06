using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.TareoConceptoCotizacion
{
    public class TareoConceptoCotizacionModel: AuditoriaBaseModel
    {
        public int CodTareo { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodConcepto { get; set; }
        public int Cantidad { get; set; }
    }
}
