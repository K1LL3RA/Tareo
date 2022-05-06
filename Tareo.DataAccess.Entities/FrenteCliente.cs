using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class FrenteCliente: AuditoriaBase
    {
        public int Cod_Frente_Cliente { get; set; }
        public int Cod_Unidad_Cliente { get; set; }
        public int Cod_Contrato_Cliente { get; set; }
        public string Frente_Cliente { get; set; }
        public UnidadCliente UnidadCliente { get; set; }
        public ContratoCliente ContratoCliente { get; set; }
    }
}
