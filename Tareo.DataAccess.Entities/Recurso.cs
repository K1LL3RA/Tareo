using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class Recurso: AuditoriaBase
    {
        public int Cod_Recurso { get; set; }
        public string Cod_Recurso_OCA { get; set; }
        public int Cod_Tipo_Recurso { get; set; }
        public string Nombres { get; set; }
        public double? Sueldo { get; set; }
        public string Proveedor { get; set; }
        public string Cod_Moneda { get; set; }
        public double? Costo_Diario { get; set; }
        public string Comentarios { get; set; }
        public TipoRecurso TipoRecurso { get; set; }
    }
}
