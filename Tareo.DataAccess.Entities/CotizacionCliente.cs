using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tareo.DataAccess.Entities.Base;

namespace Tareo.DataAccess.Entities
{
    public class CotizacionCliente: AuditoriaBase
    {
        public int Cod_Cotizacion_Cliente { get; set; }
        public int Cod_Frente_Cliente { get; set; }
        public string Numero { get; set; }
        public string Descripcion { get; set; }
        public string Cod_Moneda { get; set; }
        public double Monto_Total { get; set; }
        public double? Monto_Usado { get; set; }
        public double? Monto_Facturado { get; set; }
        public string Adjunto { get; set; }
        public FrenteCliente FrenteCliente { get; set; }
    }
}
