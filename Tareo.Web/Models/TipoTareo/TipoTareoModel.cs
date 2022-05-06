using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.TipoTareo
{
    public class TipoTareoModel
    {
        public string CodTipoTareo { get; set; }
        public string TipoTareo { get; set; }
        public bool Facturable { get; set; }
    }
}
