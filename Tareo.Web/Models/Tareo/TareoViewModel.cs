using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.Tareo
{
    public class TareoViewModel: TareoModel
    {
        public string KeyCotizacionCliente { get; set; }
        public string KeyRecurso { get; set; }
        public int CantidadConcepto { get; set; }
    }
}
