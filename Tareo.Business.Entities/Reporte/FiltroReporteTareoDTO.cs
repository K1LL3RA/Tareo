using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Reporte
{
    public class FiltroReporteTareoDTO
    {
        public int CodCliente { get; set; }
        public int? CodUnidadCliente { get; set; }
        public int? CodFrenteCliente { get; set; }
        public int? CodCotizacionCliente { get; set; }
        public int? CodTipoRecurso { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
    }
}
