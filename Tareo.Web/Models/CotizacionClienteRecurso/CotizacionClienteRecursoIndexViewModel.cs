using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.FrenteClienteRecurso
{
    public class CotizacionClienteRecursoIndexViewModel: CotizacionClienteRecursoModel
    {
        public string Nombres { get; set; }
        public string TipoRecurso { get; set; }
        public string CargoRecurso { get; set; }
        public string TipoPrecio { get; set; }
        public int CodTipoRecurso { get; set; }
    }
}
