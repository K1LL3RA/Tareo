using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Concepto
{
    public class ConceptoDTO: AuditoriaBaseDTO
    {
        public int CodConcepto { get; set; }
        public string Concepto { get; set; }
        public int CodTipoRecurso { get; set; }
    }
}
