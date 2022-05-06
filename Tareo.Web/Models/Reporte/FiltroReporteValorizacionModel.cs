using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Reporte
{
    public class FiltroReporteValorizacionModel
    {
        public int CodCliente { get; set; }
        public int CodUnidadCliente { get; set; }
        public int CodFrenteCliente { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodValorizacion { get; set; }
        public string Periodo { get; set; }
    }
}
