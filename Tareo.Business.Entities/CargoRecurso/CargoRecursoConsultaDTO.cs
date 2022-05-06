using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.CargoRecurso
{
    public class CargoRecursoConsultaDTO
    {
        public int CodContratoCliente { get; set; }
    }
    public class CargoRecursoSimpleDTO: CargoRecursoDTO
    {
        public string TipoRecurso { get; set; }
    }
}
