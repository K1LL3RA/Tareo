using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class Valorizacion: AuditoriaBase
    {
        public int Cod_Valorizacion { get; set; }
        public int Cod_Cotizacion_Cliente { get; set; }
        public int Cod_Centro_Costo { get; set; }
        public string Periodo { get; set; }
        public DateTime Fecha_Inicio { get; set; }
        public DateTime Fecha_Termino { get; set; }
        public string Cod_Moneda { get; set; }
        public double Monto_Total { get; set; }
        public string Numero_Hes { get; set; }
        public string Numero_Factura { get; set; }
        public CotizacionCliente CotizacionCliente { get; set; }
    }
}
