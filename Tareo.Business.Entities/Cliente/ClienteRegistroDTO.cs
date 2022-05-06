using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities.UnidadCliente;

namespace Tareo.Business.Entities.Cliente
{
    public class ClienteRegistroDTO : ClienteDTO
    {
        public IEnumerable<UnidadClienteDTO> Unidades { get; set; }
    }
}
