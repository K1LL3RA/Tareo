using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Valorizacion
{
    public class PreValorizacionDTO
    {
        public double MontoTotal { get; set; }
        public double SaldoContrato { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaTermino { get; set; }
        public string Periodo { get; set; }
        public IEnumerable<ValorizacionRecursoDTO> ValorizacionRecursos { get; set; }
    }
}
