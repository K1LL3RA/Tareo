using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.CotizacionCliente
{
    public class CotizacionClienteModel: CotizacionClienteBaseModel
    {
        [Display(Name = "Frente")]
        public int CodFrenteCliente { get; set; }
    }
}
