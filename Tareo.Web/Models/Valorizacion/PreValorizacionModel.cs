using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Valorizacion
{
    public class PreValorizacionModel
    {
        public double MontoTotal { get; set; }
        public double SaldoContrato { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaTermino { get; set; }
        public string Periodo { get; set; }
        public IEnumerable<ValorizacionRecursoModel> ValorizacionRecursos { get; set; }
    }
}
