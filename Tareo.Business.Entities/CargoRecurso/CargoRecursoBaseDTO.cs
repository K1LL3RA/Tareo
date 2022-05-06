using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.CargoRecurso
{
    public class CargoRecursoBaseDTO: AuditoriaBaseDTO
    {
        public int CodCargoRecurso { get; set; }
        public string CargoRecurso { get; set; }
    }
}
