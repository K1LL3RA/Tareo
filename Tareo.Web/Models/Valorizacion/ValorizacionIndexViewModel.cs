using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Valorizacion
{
    public class ValorizacionIndexViewModel: ValorizacionModel
    {
        public string FrenteCliente { get; set; }
        public string Numero { get; set; }
        public string Descripcion { get; set; }
        public string NumeroContrato { get; set; }
        public string UnidadCliente { get; set; }
    }
}
