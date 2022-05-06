using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities.CargoRecurso;

namespace Tareo.Business.Entities.ContratoCliente
{
    public class ContratoClienteRegistroDTO: ContratoClienteDTO
    {
        public IEnumerable<CargoRecursoDTO> CargoRecursos { get; set; }
    }
}
