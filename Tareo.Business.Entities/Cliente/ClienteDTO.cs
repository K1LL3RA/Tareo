using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Cliente
{
    public class ClienteDTO: AuditoriaBaseDTO
    {
        public int CodCliente { get; set; }
        public string RazonSocial { get; set; }
        public string Ruc { get; set; }
    }
}
