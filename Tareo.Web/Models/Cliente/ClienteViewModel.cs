using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Tareo.Web.Models.UnidadCliente;

namespace Tareo.Web.Models.Cliente
{
    public class ClienteViewModel: ClienteModel
    {
        public IEnumerable<UnidadClienteModel> Unidades { get; set; }
    }
}
