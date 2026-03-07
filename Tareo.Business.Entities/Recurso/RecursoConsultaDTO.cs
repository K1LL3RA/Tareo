using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.Business.Entities.Recurso
{
    public class RecursoConsultaDTO
    {
        public int CodTipoRecurso { get; set; }
        public string Nombres { get; set; }
        public string Usuario { get; set; }
    }
    public class RecursoSimpleDTO: RecursoBaseDTO
    {
        public string TipoRecurso { get; set; }
    }
}
