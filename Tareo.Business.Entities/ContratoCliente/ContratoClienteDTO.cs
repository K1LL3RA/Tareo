using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.ContratoCliente
{
    public class ContratoClienteDTO: ContratoClienteBaseDTO
    {
        public int CodCliente { get; set; }
        public int CodCentroCosto { get; set; }
        public string Sponsor { get; set; }
        public string JefeProyecto { get; set; }
    }
}
