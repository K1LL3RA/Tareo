using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Entities.Reporte
{
    public class FiltroReporteTareo
    {
        public int Cod_Cliente { get; set; }
        public int? Cod_Unidad_Cliente { get; set; }
        public int? Cod_Frente_Cliente { get; set; }
        public int? Cod_Cotizacion_Cliente { get; set; }
        public DateTime Fecha_Inicio { get; set; }
        public DateTime Fecha_Termino { get; set; }
        public int? Cod_Tipo_Recurso { get; set; }
    }
}
