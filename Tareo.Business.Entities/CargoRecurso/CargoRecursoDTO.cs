using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.CargoRecurso
{
    public class CargoRecursoDTO: CargoRecursoBaseDTO
    {
        public int CodContratoCliente { get; set; }
        public int CodTipoRecurso { get; set; }
    }
}
