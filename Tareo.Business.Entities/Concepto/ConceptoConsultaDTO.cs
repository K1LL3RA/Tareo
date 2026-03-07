using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Concepto
{
    public class ConceptoConsultaDTO
    {
        public string Concepto { get; set; }
        public string Usuario { get; set; }
    }
    public class ConceptoSimpleDTO: ConceptoDTO
    {
        public string TipoRecurso { get; set; }
    }
}
