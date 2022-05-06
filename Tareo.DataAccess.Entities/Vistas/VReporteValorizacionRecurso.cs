using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tareo.DataAccess.Entities.Vistas
{
    public class VReporteValorizacionRecurso
    {
        public int Cod_Agrupador_Tipo_Concepto { get; set; }
        public string Agrupador_Tipo_Concepto { get; set; }
        public string Tipo_Concepto { get; set; }
        public string Concepto { get; set; }
        public string Tipo_Precio { get; set; }
        public int Cod_Tipo_Precio { get; set; }
        public int? Cantidad_Meses { get; set; }
        public double Precio { get; set; }
        public int Dias_Facturados_Anterior { get; set; }
        public double Monto_Facturado_Anterior { get; set; }
        public int Dias_Facturados_Actual { get; set; }
        public double Monto_Facturado_Actual { get; set; }
        public int Dias_Facturados_Total { get; set; }
        public double Monto_Facturado_Total { get; set; }
    }
}
