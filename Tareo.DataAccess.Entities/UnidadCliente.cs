using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class UnidadCliente: AuditoriaBase
    {
        public int Cod_Unidad_Cliente { get; set; }
        public int Cod_Cliente { get; set; }
        public string Unidad_Cliente { get; set; }
    }
}
