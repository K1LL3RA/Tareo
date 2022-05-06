using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class Concepto: AuditoriaBase
    {
        public int Cod_Concepto { get; set; }
        public string CONCEPTO { get; set; }
        public int Cod_Tipo_Recurso { get; set; }
        public TipoRecurso TipoRecurso { get; set; }
    }
}
