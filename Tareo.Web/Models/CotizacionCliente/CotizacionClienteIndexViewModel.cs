using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.CotizacionCliente
{
    public class CotizacionClienteIndexViewModel: CotizacionClienteBaseModel
    {
        public string FrenteCliente { get; set; }
        public string UnidadCliente { get; set; }
        public string Contrato { get; set; }
        public string RazonSocial { get; set; }
    }
}
