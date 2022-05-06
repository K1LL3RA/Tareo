using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.FrenteCliente
{
    public class FrenteClienteDTO: AuditoriaBaseDTO
    {
        public int CodFrenteCliente { get; set; }
        public int CodUnidadCliente { get; set; }
        public int CodContratoCliente { get; set; }
        public string FrenteCliente { get; set; }
    }
}
