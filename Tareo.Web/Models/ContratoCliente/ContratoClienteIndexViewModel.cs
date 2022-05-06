using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.ContratoCliente
{
    public class ContratoClienteIndexViewModel: ContratoClienteBaseModel
    {
        public string CentroCosto { get; set; }
        public string RazonSocial { get; set; }
    }
}
