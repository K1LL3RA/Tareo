using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.Business.Entities.CotizacionClienteConcepto;
using Tareo.Business.Entities.FrenteClienteRecurso;

namespace Tareo.Business.Entities.CotizacionCliente
{
    public class CotizacionClienteRegistroDTO: CotizacionClienteDTO
    {
        public IEnumerable<CotizacionClienteRecursoDTO> Recursos { get; set; }
        public IEnumerable<CotizacionClienteConceptoDTO> Conceptos { get; set; }
    }
}
