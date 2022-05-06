using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class Tareo : AuditoriaBase
    {
        public int Cod_Tareo { get; set; }
        public int Cod_Cotizacion_Cliente { get; set; }
        public int Cod_Recurso { get; set; }
        public string Cod_Tipo_Tareo { get; set; }
        public int? Cod_Valorizacion { get; set; }
        public DateTime Fecha { get; set; }
        public bool Facturable { get; set; }
        public double? Monto_Total { get; set; }
        public FrenteCliente FrenteCliente { get; set; }
    }
}
