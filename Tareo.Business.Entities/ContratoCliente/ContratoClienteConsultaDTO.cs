using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.ContratoCliente
{
    public class ContratoClienteConsultaDTO
    {
        public int CodCliente { get; set; }
        public string NumeroContrato { get; set; }
    }
    public class ContratoClienteSimpleDTO: ContratoClienteBaseDTO
    {
        public string CentroCosto { get; set; }
        public string RazonSocial { get; set; }
    }
}
