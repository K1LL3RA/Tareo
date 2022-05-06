using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.UnidadCliente
{
    public class UnidadClienteModel
    {
        public string Key { get; set; }
        public int CodUnidadCliente { get; set; }
        public int CodCliente { get; set; }
        public string UnidadCliente { get; set; }
    }
}
