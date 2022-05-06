using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Recurso
{
    public class RecursoBaseDTO: AuditoriaBaseDTO
    {
        public int CodRecurso { get; set; }
        public string CodRecursoOCA { get; set; }
        public string Nombres { get; set; }
        public double? Sueldo { get; set; }
        public string Proveedor { get; set; }
        public string CodMoneda { get; set; }
        public double? CostoDiario { get; set; }
        public int CodTipoRecurso { get; set; }
    }
}
