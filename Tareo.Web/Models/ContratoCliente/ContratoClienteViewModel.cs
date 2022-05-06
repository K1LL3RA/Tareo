using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Web.Models.CargoRecurso;

namespace Tareo.Web.Models.ContratoCliente
{
    public class ContratoClienteViewModel: ContratoClienteModel
    {
        public IEnumerable<CargoRecursoModel> CargoRecursos { get; set; }
    }
}
