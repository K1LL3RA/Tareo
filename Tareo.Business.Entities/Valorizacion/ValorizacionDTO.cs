using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Valorizacion
{
    public class ValorizacionDTO: AuditoriaBaseDTO
    {
        public int CodValorizacion { get; set; }
        public int CodCotizacionCliente { get; set; }
        public int CodCentroCosto { get; set; }
        public string Periodo { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaTermino { get; set; }
        public string CodMoneda { get; set; }
        public double MontoTotal { get; set; }
        public string NumeroHes { get; set; }
        public string NumeroFactura { get; set; }
    }
}
