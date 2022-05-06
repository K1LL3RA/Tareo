using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.UnidadCliente
{
    public class UnidadClienteDTO: AuditoriaBaseDTO
    {
        public int CodUnidadCliente { get; set; }
        public int CodCliente { get; set; }
        public string UnidadCliente { get; set; }
    }
}
