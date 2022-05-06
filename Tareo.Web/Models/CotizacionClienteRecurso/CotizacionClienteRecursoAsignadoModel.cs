using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Tareo.Web.Models.FrenteClienteRecurso
{
    public class CotizacionClienteRecursoAsignadoModel: CotizacionClienteRecursoModel
    {
        public string Numero { get; set; }
        public string Descripcion { get; set; }
        public string RazonSocial { get; set; }
    }
}
