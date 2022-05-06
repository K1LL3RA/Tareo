using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class CargoRecurso : AuditoriaBase
    {
        public int Cod_Cargo_Recurso { get; set; }
        public int Cod_Contrato_Cliente { get; set; }
        public int Cod_Tipo_Recurso { get; set; }
        public string Cargo_Recurso { get; set; }
        public TipoRecurso TipoRecurso { get; set; }
    }
}
