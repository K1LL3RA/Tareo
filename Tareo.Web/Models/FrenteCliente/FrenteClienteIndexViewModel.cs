using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.FrenteCliente
{
    public class FrenteClienteIndexViewModel: FrenteClienteModel
    {
        public string UnidadCliente { get; set; }
        public string RazonSocial { get; set; }
        public string NumeroContrato { get; set; }
        public string Descripcion { get; set; }
    }
}
